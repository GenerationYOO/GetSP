namespace PlanningPoker.Exceptions;

public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, ErrorCode.Conflict, HttpStatusCode.Conflict) { }

    public ConflictException(string message, ErrorCode errorCode)
        : base(message, errorCode, HttpStatusCode.Conflict) { }
}