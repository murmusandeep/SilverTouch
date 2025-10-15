import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'employees',
        pathMatch: 'full'
    },
    {
        path: '',
        loadComponent: () => import('./components/employee-list/employee-list').then(m => m.EmployeeList)
    },
    {
        path: 'add-employee',
        loadComponent: () => import('./components/add-emp-page/add-emp-page').then(m => m.AddEmpPage)
    },{
        path:'emp-summary',
        loadComponent: () => import('./components/emp-summary/emp-summary').then(m => m.EmpSummary)
    }
];
