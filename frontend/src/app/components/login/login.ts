import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;

  constructor(private fb: FormBuilder){}

  ngOnInit(): void {
    this.inicializarFormulario();
  }

  private inicializarFormulario(): void{
    this.loginForm = this.fb.group({
      usuario: ['', [Validators.required]],
      senha: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  onSubmit(): void{
    if (this.loginForm.valid){
      console.log('Formulário válido! Dados prontos para enviar:', this.loginForm.value);
    }
    else{
      console.log('Formulário inválido. Preencha os campos corretamente.');
      this.loginForm.markAllAsTouched();
    }
  }

}
