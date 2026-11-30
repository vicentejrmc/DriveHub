import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;

  constructor(
    private router: Router,
    private fb: FormBuilder,
    private authService: AuthService,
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

  onSubmit(): void {
    if (this.loginForm.valid) {
      //Prepara dados para envio
      const dadosLogin = this.loginForm.value;
      console.log('Enviando dados para Backend:', dadosLogin);

      //Chamar backend e "escuta resposta"
      this.authService.login(dadosLogin).subscribe({
        next: (response) => {
          console.log('Login realizado com sucesso!', response);
          this.authService.salvarDadosAutenticacao(
            response.token,
            response.nomeUsuario,
            response.perfil,
          );
          this.router.navigate(['/home']);
        },
        error: (erro) => {
          console.error('Erro ao fazer login:', erro);
        },
      });
    } else {
      console.log('Formulário inválido. Preencha os dados corretamente.');
      this.loginForm.markAllAsTouched();
    }
  }
}
