namespace Shared.Exceptions
{
    public class InvalidDateOfJoiningException : ValidationException
    {
        public InvalidDateOfJoiningException(DateTime dateOfJoining) : base($"The DateOfJoining '{dateOfJoining:yyyy-MM-dd}' cannot be in the future.") { }
    }
}
