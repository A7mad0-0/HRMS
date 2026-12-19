import { Routes } from '@angular/router';
import { EmployeesComponent } from './components/employees/employees.component';
import { DepartmentsComponent } from './components/departments/departments.component';

export const routes: Routes = [
  //👇🏻
  // redirect if nothing in url and ( match should by only empty(full) )
  { path: '', redirectTo: '/employees', pathMatch: 'full' },
  //path to employees component
  {
    path: 'employees',
    component: EmployeesComponent,
  },
  //path to department component
  {
    path: 'departments',
    component: DepartmentsComponent,
  },
  // redirect to random shit
  { path: '**', redirectTo: '/employees' },
];
