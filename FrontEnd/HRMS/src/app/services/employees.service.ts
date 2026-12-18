import { inject, Injectable, Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Employee } from '../Interfaces/employee.interface';
// @Injectable({
//   providedIn: 'root'
// })

@Service()
export class EmployeesService {
  // old way -> to create a object for injection
  // constructor(private _http : HttpClient){

  // }
  private _http = inject(HttpClient);

  private apiUrl = 'https://localhost:7100/api/Employees';

  getByCriteria() {
    let params = new HttpParams();
    params = params.set('PositionId', '');
    params = params.set('Name', '');
    params = params.set('IsActive', '');
    return this._http.get(this.apiUrl, { params }); // return Observable<Object>
  }

  managersList(empId?: number) {
    let params = new HttpParams();
    params = params.set('empId', empId ?? '');
    return this._http.get(this.apiUrl + '/managers-list', { params });
  }

  create(employee: Employee) {
    return this._http.post(this.apiUrl, employee);
  }
}
