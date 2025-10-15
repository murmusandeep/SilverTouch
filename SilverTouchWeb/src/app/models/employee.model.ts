export interface Employee {
    employeeID: number;
    firstName: string;
    lastName: string;
    email: string;
    departmentID: number;
    departmentName?: string; // for displaying in table
    salary: number;
    dateOfJoining: string;
    isActive: boolean;
}