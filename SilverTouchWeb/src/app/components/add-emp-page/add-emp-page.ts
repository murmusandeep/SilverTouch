import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DepartmentService } from '../../services/department';
import { Department } from '../../models/department.model';
import { EmployeeService } from '../../services/employees';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-add-emp-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ToastModule],
  templateUrl: './add-emp-page.html',
  styleUrl: './add-emp-page.css',
  providers: [MessageService]
})
export class AddEmpPage {

  private departmentService = inject(DepartmentService);
  private employeeService = inject(EmployeeService);
  private messageService = inject(MessageService);
  departments = signal<Department[]>([]);
  employeeForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.employeeForm = this.fb.group({
      firstName: ['', [Validators.required, Validators.minLength(2)]],
      lastName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      departmentId: [null, Validators.required],
      salary: ['', [Validators.required, Validators.min(0)]],
      dateOfJoining: ['', Validators.required],
      isActive: [true]  // Default to true (active)
    });
  }
  ngOnInit(): void {
    this.loadDepartments();
  }

  loadDepartments() {
    this.departmentService.getDepartments().subscribe({
      next: (data) => {
        this.departments.set(data);
      },
      error: (err) => console.error('Error loading departments:', err)
    });
  }

  onSubmit(): void {
    if (this.employeeForm.valid) {
      this.employeeService.addEmployee(this.employeeForm.value).subscribe({
        next: (response) => {
          console.log('Employee added successfully:', response);
          this.employeeForm.reset();
        },
        error: (err) => this.messageService.add({ severity: 'error', summary: 'Error', detail: err.error.Message })
      });
      // You can make an API call here to submit the form data
    } else {
      console.log('Form is invalid!');
    }
  }
}
