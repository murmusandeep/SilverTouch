Prerequisites

    .NET 9 SDK or higher
    SQL Server (Express/Dev/Instance)
    Node.js + Angular CLI
    Visual Studio / VS Code

Database Setup

    Open EmployeeDB.sql in SSMS and run it. This will:
    Create EmployeeDB
    Create tables, sample data
    Create vw_EmployeeDetails, sp_GetEmployeesByDepartment, sp_AddNewEmployee, sp_GetEmployeeProjectSummary
    Confirm DB exists and contains data.

Backend (API)

    Open the EmployeeApi project in Visual Studio or VS Code.
    Update appsettings.json connection string to your SQL Server instance.
    If you haven't scaffolded models, run:
    dotnet ef dbcontext scaffold "Server=YOUR_SERVER;Database=EmployeeDB;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -o Models -f --context EmployeeDbContext


dotnet restore

    dotnet run (or run from Visual Studio). API runs at https://localhost:5001 (default).

APIs:

    GET /api/employees → list from view
    GET /api/employees/department/{id} → uses sp_GetEmployeesByDepartment
    POST /api/employees → uses sp_AddNewEmployee
    GET /api/departments → list departments
    GET /api/employees/projects → uses sp_GetEmployeeProjectSummary
    GET /api/employees/filter → LINQ filter endpoint

Frontend (Angular)

    cd employee-frontend
    Update src/environments/environment.ts API base url (point to backend).
    npm install
    ng serve — open http://localhost:4200.

Notes

    Make sure CORS is enabled in backend if frontend runs from different origin (builder.Services.AddCors(...) then allow).
    DB-First: re-scaffold models when DB changes or manually maintain partial classes.

Validation & LINQ Use

    Server-side validation is implemented via DataAnnotations (Required, MaxLength, EmailAddress, Range).
    Unique email is enforced by DB UNIQUE constraint; API checks for duplicates and returns 409 Conflict if email exists.
    DateOfJoining validation (not in future) done on server and client.
    Filtering endpoint uses LINQ and supports pagination, sorting, multi-criteria filtering.
    Aggregation example: sp_GetEmployeeProjectSummary implemented in SQL; you can also use LINQ to group and average salaries by department:
    var avgByDept = await _db.Employees.GroupBy(e => e.DepartmentID)
        .Select(g => new { DeptId = g.Key, AvgSalary = g.Average(x => x.Salary), Count = g.Count() })
        .ToListAsync();