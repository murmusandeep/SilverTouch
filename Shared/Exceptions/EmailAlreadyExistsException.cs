namespace Shared.Exceptions
{
    public class EmailAlreadyExistsException : ConflictException
    {
        public EmailAlreadyExistsException(string email) : base($"The email '{email}' already exists in the database.") { }
    }
}
