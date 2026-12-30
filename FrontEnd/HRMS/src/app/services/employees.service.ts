import { inject, Injectable, Service } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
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

  getByCriteria(searchObj: any) {
    // let token = localStorage.getItem('token');
    // let headers = new HttpHeaders().set('Authorization', `Bearer ${token}`);

    let params = new HttpParams();
    params = params.set('PositionId', searchObj.positionId ?? '');
    params = params.set('Name', searchObj.name ?? '');
    params = params.set('IsActive', searchObj.isActive ?? '');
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
  getById(id: number) {
    return this._http.get(this.apiUrl + `/${id}`);
  }
  update(employee: Employee) {
    return this._http.put(this.apiUrl + `/${employee.id}`, employee);
  }
  delete(id: number) {
    return this._http.delete(this.apiUrl + `/${id}`);
  }
}
