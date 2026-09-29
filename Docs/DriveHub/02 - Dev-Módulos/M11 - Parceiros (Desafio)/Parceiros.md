##### [[001 - Visão Geral | Voltar]]
--------
## Visão Geral

O módulo de Parceiros é um módulo adicional do DriveHub.

O módulo é responsável pelo cadastro e gerenciamento dos parceiros que poderão estar associados aos cupons oferecidos pela locadora.

Cada parceiro possuirá apenas um nome.

---
## Requisitos Funcionais

### RF PAR-01 - Cadastrar e Editar Parceiro

O sistema deverá permitir o cadastro e a edição de parceiros.

O cadastro do parceiro deverá possuir:

- Nome

### RF PAR-02 - Excluir Parceiro

O sistema deverá permitir a exclusão de parceiros.

Não deverá ser possível excluir um parceiro enquanto ele estiver vinculado a um cupom.

### RF PAR-03 - Visualizar Parceiros

O sistema deverá permitir a visualização dos parceiros cadastrados.

A listagem deverá apresentar:

- ID
- Nome do Parceiro

---

## Regras de Negócio

### RN PAR-01
Um parceiro deverá possuir um nome.

### RN PAR-02
Um parceiro não poderá ser excluído enquanto estiver vinculado a um cupom.

### RN PAR-03
Um parceiro poderá estar relacionado a cupons.

---
## Pendências e Dúvidas

### PD PAR-01 - Nome do Parceiro

Quais regras de validação deverão ser aplicadas ao nome do parceiro?

### PD PAR-02 - Duplicidade

Será permitido cadastrar dois parceiros com o mesmo nome?

### PD PAR-03 - Edição

Um parceiro poderá ter seu nome alterado enquanto estiver vinculado a um cupom?

---
## Decisões Técnicas

### DT PAR-01 - Relacionamento com Cupons

O parceiro deverá possuir relacionamento com os cupons cadastrados no módulo de Cupons.

As regras de integridade desse relacionamento deverão impedir a exclusão de um parceiro que possua vínculo com cupom.

---
## Observações Técnicas

- O módulo faz parte dos módulos de desafio.
- O parceiro possui somente o nome como dado cadastral.
- O módulo possui relação com Cupons.
- A exclusão deverá preservar a integridade dos cupons.