namespace Shared.Exceptions
{
    public class EmployeeNotFound : NotFoundException
    {
        public EmployeeNotFound(int Id) : base($"The Employee with Id: {Id} doesn't exist in the database.") { }
    }
}
