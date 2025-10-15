namespace Shared.Exceptions
{
    public class EmployeeNotFoundByDepartmentIdException : NotFoundException
    {
        public EmployeeNotFoundByDepartmentIdException(int Id) : base($"The Department with Id: {Id}, Employee doesn't exist in the database.") { }
    }
}
