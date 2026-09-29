##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Condutores é responsável pelo cadastro e gerenciamento dos condutores que poderão realizar aluguéis de veículos.

Os condutores possuem dados pessoais e informações relacionadas à Carteira Nacional de Habilitação (CNH).

O módulo possui relação com o módulo de [[M6 - Clientes]], pois o condutor poderá estar associado a um cliente.

---

## Requisitos Funcionais

### RF COND-01 - Inserir Condutor

O sistema deverá permitir o cadastro de condutores.

O cadastro deverá possuir:

- Nome
- E-mail
- CPF
- CNH
- Validade da CNH
- Telefone
- Cliente

### RF COND-02 - Editar Condutor

O sistema deverá permitir a edição dos dados dos condutores.

### RF COND-03 - Excluir Condutor

O sistema deverá permitir a exclusão de condutores.

Não deverá ser possível excluir um condutor que esteja relacionado a um aluguel ainda não concluído.

### RF COND-04 - Visualizar Condutores

O sistema deverá permitir a visualização dos condutores cadastrados.

A listagem deverá apresentar:

- ID
- Nome
- Cliente
- CPF
- CNH
- Validade da CNH

---

## Regras de Negócio

### RN COND-01 - Cliente

O condutor deverá estar associado a um cliente.

### RN COND-02 - CPF

Todo condutor deverá possuir CPF.

### RN COND-03 - CNH

Todo condutor deverá possuir CNH e sua respectiva validade.

### RN COND-04 - Validade da CNH

A validade da CNH deverá ser armazenada para permitir sua verificação durante o processo de aluguel.

### RN COND-05 - Restrição de Exclusão

Um condutor não poderá ser excluído enquanto estiver relacionado a um aluguel ainda não concluído.

### RN COND-06 - Utilização no Aluguel

O condutor deverá ser utilizado pelo módulo [[M9 - Aluguéis]] durante o processo de aluguel.

---

## Pendências e Dúvidas

### PD COND-01 - Tipo de Cliente

O condutor poderá estar associado tanto a uma Pessoa Física quanto a uma Pessoa Jurídica?

### PD COND-02 - Condutor sem Cliente

Será permitido cadastrar um condutor sem vinculá-lo inicialmente a um cliente?

### PD COND-03 - CPF

O CPF do condutor deverá ser único?

### PD COND-04 - CNH

A CNH deverá ser única entre os condutores?

### PD COND-05 - Validade da CNH

Um condutor com CNH vencida poderá ser cadastrado?

### PD COND-06 - Aluguel com CNH Vencida

Um condutor com CNH vencida poderá realizar um aluguel?

### PD COND-07 - Edição

Quais dados do condutor poderão ser alterados enquanto ele estiver relacionado a um aluguel em andamento?

### PD COND-08 - Cliente Pessoa Jurídica

Como deverá funcionar o vínculo entre condutor e Pessoa Jurídica?

Uma mesma Pessoa Jurídica poderá possuir vários condutores?

### PD COND-09 - Condutor Pessoa Física

Um cliente Pessoa Física poderá ser utilizado diretamente como condutor ou deverá possuir um cadastro específico de condutor?

---

## Decisões Técnicas

### DT COND-01 - Identificação

Cada condutor deverá possuir um identificador único.

### DT COND-02 - Associação com Cliente

O condutor deverá manter uma referência ao cliente ao qual está associado.

### DT COND-03 - Integridade dos Aluguéis

As regras de exclusão deverão preservar a integridade dos aluguéis em andamento.

### DT COND-04 - Validação no Aluguel

O módulo [[M9 - Aluguéis]] deverá validar as informações necessárias do condutor antes de permitir a realização do aluguel.

Entre essas informações está a validade da CNH.

### DT COND-05 - Multi-Tenancy

O condutor deverá pertencer à empresa à qual seu cadastro está vinculado.

Um condutor não deverá ser acessível por outra empresa.

---

## Observações Técnicas

- O módulo depende de [[M6 - Clientes]].
- O módulo possui relação com [[M9 - Aluguéis]].
- O cadastro do condutor possui informações específicas da CNH.
- As regras de utilização do condutor durante um aluguel serão detalhadas no módulo [[M9 - Aluguéis]].
- As regras específicas do vínculo entre condutor e cliente ainda precisam ser definidas.
- As validações de CPF, CNH e validade da CNH ainda precisam ser definidas.