namespace Shared.Exceptions
{
    public class ConflictException : Exception
    {
        protected ConflictException(string message) : base(message) { }
    }
}
