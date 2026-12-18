import { HttpClient } from '@angular/common/http';
import { inject, Injectable, Service } from '@angular/core';

@Service()
export class LookupsService {
  private _http = inject(HttpClient);

  private apiUrl = 'https://localhost:7100/api/Lookups';

  byMajorCode(majorCode: number) {
    return this._http.get(this.apiUrl + `/by-major-code/${majorCode}`);
  }
}
