import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment.development';
import { Employee } from '../models/employee.model';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {

  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl + '/employees';

  getAllEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(this.baseUrl);
  }

  getEmployeesByDepartment(departmentId: number): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${this.baseUrl}/department/${departmentId}`);
  }

  getFilteredEmployees(params: any): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${this.baseUrl}/filter`, { params });
  }

  addEmployee(formdata: any) {
    return this.http.post(`${this.baseUrl}`, formdata);
  }

  getEmployeeProjectSummary() {
    return this.http.get(`${this.baseUrl}/projects`);
  }

  filterEmployees(params: any) {
    return this.http.get(`${this.baseUrl}/employees/filter`, { params });
  }
}
