using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;
using Silo.Contracts;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Phase1")]
namespace Silo.Windows;

public sealed class Channel(Request operation)
{
    // SID is used only for kernel object isolation, never saved or shown.
    private static readonly SecurityIdentifier User = CurrentUser();
    private static SecurityIdentifier CurrentUser()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return identity.User!;
    }

    public string Name { get; } = $"Silo.v1.{User}.{operation}";

    public Mutex Claim(out bool first) => new(true, Name,
        new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false }, out first);

    public async Task<bool> SendAsync(CancellationToken stop)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(stop);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            using var pipe = new NamedPipeClientStream(".", Name, PipeDirection.InOut,
                PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly, TokenImpersonationLevel.Identification);
            await pipe.ConnectAsync(deadline.Token);
            if (operation == Request.Activate && GetNamedPipeServerProcessId(pipe.SafePipeHandle, out var pid))
                AllowSetForegroundWindow(pid);
            await pipe.WriteAsync(new byte[] { (byte)operation }, deadline.Token);
            byte[] response = new byte[1];
            return await pipe.ReadAsync(response, deadline.Token) == 1 && response[0] == (byte)Reply.Accepted;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or OperationCanceledException or TimeoutException)
        {
            return false;
        }
    }

    public Task ListenAsync(Func<CancellationToken, Task> handle, CancellationToken stop) =>
        Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(async () =>
        {
            while (!stop.IsCancellationRequested)
            {
                try
                {
                    using var pipe = Create(Name, User);
                    await pipe.WaitForConnectionAsync(stop);
                    using var deadline = CancellationTokenSource.CreateLinkedTokenSource(stop);
                    deadline.CancelAfter(TimeSpan.FromSeconds(6));
                    var token = deadline.Token;
                    byte[] message = new byte[2];
                    var valid = await pipe.ReadAsync(message, token) == 1 &&
                        message[0] == (byte)operation;
                    // Drain the remainder of a rejected oversized frame only after replying.
                    var disconnected = valid ? pipe.ReadAsync(message.AsMemory(), token).AsTask() : null;
                    if (valid)
                    {
                        var work = handle(token);
                        if (await Task.WhenAny(work, disconnected!) == disconnected)
                            deadline.Cancel();
                        await work;
                    }
                    await pipe.WriteAsync(new byte[] { (byte)(valid ? Reply.Accepted : Reply.Rejected) }, token);
                    // Keep the reply available until the client reads and disconnects.
                    if (disconnected != null) _ = await disconnected;
                    else
                    {
                        byte[] discard = new byte[512];
                        _ = await pipe.ReadAsync(discard, token);
                    }
                }
                catch (OperationCanceledException) { }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    await Task.Delay(50);
                }
            }
        })));

    // Deny network tokens as well as rejecting remote opens at the pipe driver.
    internal static unsafe NamedPipeServerStream Create(string name, SecurityIdentifier allowed)
    {
        var descriptor = new RawSecurityDescriptor($"D:P(D;;GA;;;NU)(A;;GA;;;{allowed})");
        byte[] bytes = new byte[descriptor.BinaryLength];
        descriptor.GetBinaryForm(bytes, 0);
        fixed (byte* ptr = bytes)
        {
            var security = new Attributes { Size = sizeof(Attributes), Descriptor = (nint)ptr };
            const uint duplexOverlapped = 3 | 0x40000000;
            const uint messageTypeReadModeRejectRemote = 4 | 2 | 8;
            var handle = CreateNamedPipeW(@"\\.\pipe\" + name, duplexOverlapped,
                messageTypeReadModeRejectRemote, 4, 512, 512, 0, ref security);
            if (handle.IsInvalid)
                throw new IOException("Pipe creation failed", Marshal.GetLastWin32Error());
            return new NamedPipeServerStream(PipeDirection.InOut, true, false, handle);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Attributes { public int Size; public nint Descriptor; public int Inherit; }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
    private static extern SafePipeHandle CreateNamedPipeW(string path, uint access, uint mode,
        uint instances, uint output, uint input, uint timeout, ref Attributes security);
    [DllImport("kernel32.dll")]
    private static extern bool GetNamedPipeServerProcessId(SafePipeHandle pipe, out uint pid);
    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(uint pid);
}
