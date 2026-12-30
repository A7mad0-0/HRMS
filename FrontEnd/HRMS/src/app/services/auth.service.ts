import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';

@Service()
export class AuthService {
  private _http = inject(HttpClient);

  private apiUrl = 'https://localhost:7100/api/Auth';

  login(loginForm: any) {
    return this._http.post(this.apiUrl, loginForm);
  }
}
