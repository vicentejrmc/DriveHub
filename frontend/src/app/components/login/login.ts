import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { ChangeDetectorRef } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, NavbarComponent],
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;
  errorMessage = '';
  isLoading = false;
  showPassword = false;

  constructor(
    private router: Router,
    private fb: FormBuilder,
    private authService: AuthService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.inicializarFormulario();
  }

  private inicializarFormulario(): void {
    this.loginForm = this.fb.group({
      usuario: ['', [Validators.required]],
      senha: ['', [Validators.required, Validators.minLength(6)]],
    });
  }

  get usuario() {
    return this.loginForm.get('usuario');
  }

  get senha() {
    return this.loginForm.get('senha');
  }

  onSubmit(): void {
    this.errorMessage = '';
    if (this.loginForm.valid) {
      this.isLoading = true;
      this.cdr.markForCheck();
      //Prepara dados para envio
      const dadosLogin = this.loginForm.value;
      console.log('Enviando dados para Backend:', dadosLogin);

      //Chamar backend e "escuta resposta"
      this.authService.login(dadosLogin).subscribe({
        next: (response) => {
          this.isLoading = false;
          this.cdr.markForCheck();
          console.log('Login realizado com sucesso!', response);
          this.authService.salvarDadosAutenticacao(
            response.token,
            response.nomeUsuario,
            response.perfil,
          );
          this.router.navigate(['/home']);
        },
        error: (erro) => {
          this.isLoading = false;
          this.cdr.markForCheck();
          this.errorMessage =
            erro.error?.message || 'Falha de autenticação. Verifique Crendenciais';
        },
      });
    } else {
      console.log('Formulário inválido. Preencha os dados corretamente.');
      this.loginForm.markAllAsTouched();
    }
  }
  tornarSenhaVisivel(): void {
    this.showPassword = !this.showPassword;
  }
}
