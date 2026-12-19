namespace Silo.Contracts;

// One message per connection. Each request and acknowledgement is exactly one byte.
public enum Request : byte { Activate = 1, Status = 2 }
public enum Reply : byte { Accepted = 1, Rejected = 2 }
