import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Employee } from '../../models/employee.model';
import { Department } from '../../models/department.model';
import { EmployeeService } from '../../services/employees';
import { DepartmentService } from '../../services/department';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { SelectModule } from 'primeng/select';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

// import { DropdownModule } from 'primeng/dropdown';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, FormsModule, ButtonModule, TableModule, SelectModule, ToastModule],
  templateUrl: './employee-list.html',
  styleUrls: ['./employee-list.css'],
  providers: [MessageService]
})
export class EmployeeList implements OnInit {
  private employeeService = inject(EmployeeService);
  private departmentService = inject(DepartmentService);
  private messageService = inject(MessageService);

  // --- Signals ---
  employees = signal<Employee[]>([]);
  displayEmployees: any;
  departments = signal<Department[]>([]);
  selectedDepartment = signal<number | null>(null);
  searchTerm = signal<string>('');
  sortColumn = signal<string>('');
  sortDirection = signal<'asc' | 'desc'>('asc');
  page = signal<number>(1);
  pageSize = 5;

  selectedDept: any = null;

  filteredEmployees = signal<Employee[]>([]);
  departmentOptions: any;



  ngOnInit(): void {
    this.loadDepartments();
    this.loadEmployees();
  }

  loadDepartments() {
    this.departmentService.getDepartments().subscribe({

      next: (data) => {
        data = [{ departmentId: 0, departmentName: 'All Departments' }, ...data];
        this.departments.set(data);
      },
      error: (err) => console.error('Error loading departments:', err)
    });
  }

  loadEmployees() {
    this.employeeService.getAllEmployees().subscribe({
      next: (data) => {
        this.employees.set(data);
        this.filteredEmployees.set(data);
        console.log('Employees loaded:', data);
      },
      error: (err) => console.error('Error loading employees:', err)
    });
  }

  filterByDepartment() {
    if (this.selectedDept) {
      if (this.selectedDept.departmentId === 0) {
        // If "All Departments" is selected, show all employees
        this.loadEmployees();
      } else {
        this.employeeService.getEmployeesByDepartment(this.selectedDept.departmentId).subscribe({
          next: (data) => {
            console.log('Filtered Employees:', data);
            this.filteredEmployees.set(data);
          },
          error: (err) => {
            this.messageService.add({severity: 'error', summary: 'Error', detail: err.error.Message });
            console.error('Error filtering employees by department:', err)
          }
        });
      }
    }
  }

}
