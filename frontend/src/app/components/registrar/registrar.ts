import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ReactiveFormsModule } from '@angular/forms';
import { ChangeDetectorRef } from '@angular/core';
import { CnpjMaskDirective } from '../../directives/cnpj-mask.directive';
import { cnpjValidador } from '../../utils/cnpj-validador';

@Component({
  imports: [ReactiveFormsModule, CnpjMaskDirective],
  selector: 'app-registrar',
  styleUrl: './registrar.css',
  templateUrl: './registrar.html',
})
export class RegistrarComponent implements OnInit {
  formRegistro!: FormGroup;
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
    this.formRegistro = this.fb.group({
      nomeEmpresa: ['', Validators.required],
      cnpj: ['', [Validators.required, cnpjValidador()]],
      nomeUsuario: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      senha: ['', Validators.required],
    });
  }

  onSubmit() {
    this.errorMessage = '';
    if (this.formRegistro.valid) {
      this.isLoading = true;
      this.cdr.markForCheck();
      this.authService.registrar(this.formRegistro.value).subscribe({
        next: () => {
          this.isLoading = false;
          this.cdr.markForCheck();
          this.router.navigate(['/']);
        },
        error: (err) => {
          this.isLoading = false;
          this.cdr.markForCheck();
          this.errorMessage = err.error?.message || 'Falha ao registrar. Tente novamente';
        },
      });
    } else {
      this.formRegistro.markAllAsTouched();
    }
  }
  tornarSenhaVisivel(): void {
    this.showPassword = !this.showPassword;
  }
}
