import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { EmployeeService } from './services/employees';

import { MenuItem } from 'primeng/api';
import { Menubar } from 'primeng/menubar';
import { CommonModule } from '@angular/common';
// import { EmployeeList } from "./components/employee-list/employee-list";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule, Menubar],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  items: MenuItem[] | undefined;
  constructor(private router: Router) { }

  ngOnInit() {
    this.items = [
      {
        label: 'Home',
        routerLink: '/',
      },
      {
        label: 'Add Employee',
        routerLink: '/add-employee',
      },
      {
        label: 'Employee Summary',
        routerLink: '/emp-summary',
      }
    ];
  }

}
