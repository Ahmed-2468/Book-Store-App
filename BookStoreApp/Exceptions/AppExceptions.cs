namespace BookStoreApp.Exceptions;

public class NotFoundException : Exception { public NotFoundException(string m) : base(m) { } }
public class BadRequestException : Exception { public BadRequestException(string m) : base(m) { } }
public class ConflictException : Exception { public ConflictException(string m) : base(m) { } }