import { Component, inject, signal } from '@angular/core';
import { EmployeeService } from '../../services/employees';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-emp-summary',
  imports: [CommonModule],
  templateUrl: './emp-summary.html',
  styleUrl: './emp-summary.css'
})
export class EmpSummary {
  private employeeService = inject(EmployeeService);
  EmpWithProjectCount=signal<any>([]);

  ngOnInit(): void {
    this.loadEmployeeProjectSummary();
  }
  loadEmployeeProjectSummary(){
    this.employeeService.getEmployeeProjectSummary().subscribe({
      next: (data) => {
        this.EmpWithProjectCount.set(data);
        console.log(this.EmpWithProjectCount);
      },
      error: (err) => console.error('Error loading employee project summary:', err)
    });
  }

}
