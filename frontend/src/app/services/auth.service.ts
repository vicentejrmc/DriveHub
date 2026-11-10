import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";

import { LoginDto } from "../models/login.dto";
import { AuthResponseDto } from "../models/auth-response.dto";

@Injectable({
  providedIn: 'root'
})
export class AuthService{

  private apiUrl = 'http://localhost:5221/api/auth'

  constructor(private http: HttpClient){ }

  //métodos
  login(dto: LoginDto): Observable<AuthResponseDto>{
    return this.http.post<AuthResponseDto>(`${this.apiUrl}/login`, dto);
  }


}
