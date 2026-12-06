import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Router } from '@angular/router';
import { environment } from '../../environments/environments';

import { LoginDto } from '../models/login.dto';
import { AuthResponseDto } from '../models/auth-response.dto';
import { RegistrarEmpresaDto } from '../models/registrar-empresa.dto';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private apiUrl = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private router: Router,
  ) {}

  //métodos
  login(dto: LoginDto): Observable<AuthResponseDto> {
    return this.http.post<AuthResponseDto>(`${this.apiUrl}/login`, dto);
  }

  registrar(dto: RegistrarEmpresaDto) {
    return this.http.post<void>(`${this.apiUrl}/registrar`, dto);
  }

  logout(): void {
    localStorage.removeItem('drivehub_token');
    localStorage.removeItem('drivehub_usuario');
    localStorage.removeItem('drivehub_perfil');
    this.router.navigate(['/']);
  }

  salvarDadosAutenticacao(token: string, usuario: string, perfil: string): void {
    localStorage.setItem('drivehub_token', token);
    localStorage.setItem('drivehub_usuario', usuario);
    localStorage.setItem('drivehub_perfil', perfil);
  }

  obterToken(): string | null {
    return localStorage.getItem('drivehub_token');
  }

  obterUsuario(): string | null {
    return localStorage.getItem('drivehub_usuario');
  }

  obterPerfil(): string | null {
    return localStorage.getItem('drivehub_perfil');
  }
}
