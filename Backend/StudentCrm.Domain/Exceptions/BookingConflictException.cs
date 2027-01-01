namespace StudentCrm.Domain.Exceptions;

/// <summary>Conflict (capacity, overlap, concurrent winner). Maps to HTTP 409.</summary>
public class BookingConflictException : Exception
{
    public BookingConflictException(string message) : base(message) { }
    public BookingConflictException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>Capacity-specific conflict. A BookingConflictException so races map to 409.</summary>
public class CapacityExceededException : BookingConflictException
{
    public CapacityExceededException(string message) : base(message) { }
    public CapacityExceededException(string message, Exception innerException)
        : base(message, innerException) { }
}
