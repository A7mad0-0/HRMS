import { inject, Injectable, Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
// @Injectable({
//   providedIn: 'root'
// })

@Service()
export class EmployeesService {
  // old way -> to create a object for injection
  // constructor(private _http : HttpClient){

  // }
  private _http = inject(HttpClient);

  getByCriteria() {
    let params = new HttpParams();
    params = params.set('PositionId', '');
    params = params.set('Name', '');
    params = params.set('IsActive', '');
    return this._http.get('https://localhost:7100/api/Employees', { params }); // return Observable<Object>
  }
}
