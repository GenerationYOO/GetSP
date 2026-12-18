namespace PlanningPoker.Exceptions
{
    public class ForbiddenException : AppException
    {
        public ForbiddenException(string message)
            : base(message, ErrorCode.Forbidden, HttpStatusCode.Forbidden)
        {
        }
    }
}