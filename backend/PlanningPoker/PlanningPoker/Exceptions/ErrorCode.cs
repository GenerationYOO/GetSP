namespace PlanningPoker.Exceptions
{
    public enum ErrorCode
    {
        ValidationError = 0,
        EmailAlreadyExists = 1,
        InvalidCredentials = 2,
        UserNotFound = 3,
        TokenExpired = 4,
        TokenInvalid = 5,
        Forbidden = 6,
        Conflict = 7,             
        SessionAlreadyStarted = 8,  
        RoundNotRevealed = 9        
    }
}
