##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Clientes é responsável pelo cadastro e gerenciamento dos clientes da empresa.

O sistema deverá permitir o cadastro de clientes como:

- Pessoa Física (PF);
- Pessoa Jurídica (PJ).

Uma Pessoa Física poderá ser vinculada a uma Pessoa Jurídica.

Os clientes serão utilizados posteriormente no processo de aluguel de veículos.

---

## Requisitos Funcionais

### RF CLI-01 - Inserir Cliente

O sistema deverá permitir o cadastro de clientes.

O cadastro deverá permitir a identificação do tipo de cliente:

- Pessoa Física;
- Pessoa Jurídica.

### RF CLI-02 - Cadastrar Pessoa Física

O cadastro de Pessoa Física deverá possuir:

- Nome
- CPF
- RG
- CNH
- Telefone
- Endereço

Uma Pessoa Física poderá ser vinculada a uma Pessoa Jurídica.

### RF CLI-03 - Cadastrar Pessoa Jurídica

O cadastro de Pessoa Jurídica deverá possuir:

- Nome
- CNPJ
- Telefone
- Endereço

Uma Pessoa Jurídica deverá possuir um condutor para realizar um aluguel.

### RF CLI-04 - Editar Cliente

O sistema deverá permitir a edição dos dados dos clientes.

### RF CLI-05 - Excluir Cliente

O sistema deverá permitir a exclusão de clientes.

Não deverá ser possível excluir um cliente que esteja relacionado a um aluguel ainda não concluído.

### RF CLI-06 - Visualizar Clientes

O sistema deverá permitir a visualização dos clientes cadastrados.

A listagem deverá apresentar:

- ID
- Nome
- Telefone
- Documentos
- Tipo de cliente

---

## Regras de Negócio

### RN CLI-01 - Tipo de Cliente

Todo cliente deverá ser identificado como:

- Pessoa Física; ou
- Pessoa Jurídica.

### RN CLI-02 - Pessoa Física

Uma Pessoa Física poderá ser vinculada a uma Pessoa Jurídica.

### RN CLI-03 - Pessoa Jurídica e Condutor

Uma Pessoa Jurídica deverá possuir um condutor para realizar um aluguel.

O condutor deverá estar relacionado ao cadastro de cliente conforme as regras definidas no módulo [[M7 - Condutores]].

### RN CLI-04 - Restrição de Exclusão

Um cliente não poderá ser excluído enquanto estiver relacionado a um aluguel ainda não concluído.

### RN CLI-05 - Documentação

Pessoa Física deverá possuir os documentos definidos para seu cadastro.

Pessoa Jurídica deverá possuir seu documento de identificação empresarial.

---

## Pendências e Dúvidas

### PD CLI-01 - CPF

O CPF deverá ser único entre os clientes Pessoa Física?

### PD CLI-02 - CNPJ

O CNPJ deverá ser único entre os clientes Pessoa Jurídica?

### PD CLI-03 - Validação dos Documentos

Quais regras de validação deverão ser aplicadas ao CPF, RG e CNPJ?

### PD CLI-04 - CNH

A CNH deverá ser obrigatória para todo cliente Pessoa Física ou somente para clientes que também atuarem como condutores?

### PD CLI-05 - Endereço

Quais informações deverão compor o endereço?

### PD CLI-06 - Vínculo PF e PJ

Uma Pessoa Física poderá estar vinculada a mais de uma Pessoa Jurídica?

### PD CLI-07 - Exclusão de Cliente

O que deverá acontecer com o vínculo entre Pessoa Física e Pessoa Jurídica quando uma das partes for excluída?

### PD CLI-08 - Cliente em Aluguel Concluído

O cliente poderá ser excluído quando possuir somente aluguéis já concluídos?

### PD CLI-09 - Edição

Existem dados de clientes que não poderão ser alterados depois de cadastrados?

---

## Decisões Técnicas

### DT CLI-01 - Identificação

Cada cliente deverá possuir um identificador único.

### DT CLI-02 - Tipo de Cliente

O cadastro deverá identificar explicitamente se o cliente é Pessoa Física ou Pessoa Jurídica.

### DT CLI-03 - Integridade dos Aluguéis

As regras de exclusão deverão preservar a integridade dos aluguéis em andamento.

### DT CLI-04 - Relação PF e PJ

A relação entre Pessoa Física e Pessoa Jurídica deverá ser armazenada de forma que permita identificar o vínculo entre os clientes.

### DT CLI-05 - Relação com Condutores

A estrutura do cliente deverá permitir sua utilização pelo módulo [[M7 - Condutores]], respeitando as regras definidas naquele módulo.

### DT CLI-06 - Multi-Tenancy

O cliente deverá pertencer à empresa à qual seu cadastro está vinculado.

Um cliente não deverá ser acessível por outra empresa.

---

## Observações Técnicas

- O módulo não depende funcionalmente de outro módulo para seu cadastro básico.
- O módulo possui relação com [[M7 - Condutores]].
- O módulo possui relação com [[M9 - Aluguéis]].
- Pessoa Física e Pessoa Jurídica são tipos distintos de cliente.
- Uma Pessoa Física poderá possuir vínculo com uma Pessoa Jurídica.
- As regras específicas relacionadas aos condutores serão detalhadas no módulo [[M7 - Condutores]].
- As regras de utilização do cliente durante o aluguel serão detalhadas no módulo [[M9 - Aluguéis]].