export function validarCnpj(cnpj: string): boolean {
  const digitos = cnpj.replace(/\D/g, '');

  if (digitos.length !== 14) {
    return false;
  }

  if (/^(\d)\1{13}$/.test(digitos)) {
    return false;
  }

  const pesos1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
  let soma1 = 0;
  for (let i = 0; i < 12; i++) {
    soma1 += parseInt(digitos[i]) * pesos1[i];
  }
  const resto1 = soma1 % 11;
  const digito1 = resto1 < 2 ? 0 : 11 - resto1;

  if (parseInt(digitos[12]) !== digito1) {
    return false;
  }

  const pesos2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
  let soma2 = 0;
  for (let i = 0; i < 13; i++) {
    soma2 += parseInt(digitos[i]) * pesos2[i];
  }
  const resto2 = soma2 % 11;
  const digito2 = resto2 < 2 ? 0 : 11 - resto2;

  return parseInt(digitos[13]) === digito2;
}

import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function cnpjValidador(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const valido = validarCnpj(control.value);
    return valido ? null : { cnpjInvalido: { value: control.value } };
  };
}
