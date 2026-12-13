import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';

@Component({
  imports: [],
  standalone: true,
  selector: 'app-navbar',
  styleUrl: './navbar.css',
  templateUrl: './navbar.html',
})
export class NavbarComponent implements OnInit {
  nomeUsuario = '';

  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    this.nomeUsuario = this.authService.obterUsuario() || '';
  }

  onLogout() {
    this.authService.logout();
  }
} //fim da classe
