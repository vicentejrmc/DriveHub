##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Funcionários é responsável pelo cadastro e gerenciamento dos funcionários da empresa no DriveHub.

O módulo contempla o cadastro, edição, exclusão e visualização dos funcionários, respeitando as permissões de acesso de acordo com o perfil do usuário.

Os funcionários poderão acessar o sistema, porém possuirão permissões diferentes das atribuídas ao administrador.

---

## Requisitos Funcionais

### RF FUNC-01 - Inserir Funcionário

O sistema deverá permitir que o administrador cadastre funcionários.

O cadastro deverá possuir:

- Nome
- Data de admissão
- Salário

### RF FUNC-02 - Editar Funcionário

O sistema deverá permitir a edição dos dados de um funcionário.

O administrador poderá editar os dados dos funcionários.

O funcionário poderá editar seus próprios dados, respeitando as regras definidas para seu perfil.

### RF FUNC-03 - Excluir Funcionário

O sistema deverá permitir que o administrador exclua funcionários.

Não deverá ser possível excluir um funcionário relacionado a um aluguel ainda não concluído.

### RF FUNC-04 - Visualizar Funcionários

O sistema deverá permitir a visualização dos funcionários cadastrados.

A listagem deverá apresentar:

- ID
- Nome
- Data de admissão
- Salário

### RF FUNC-05 - Acessar como Funcionário

O sistema deverá permitir que funcionários cadastrados acessem o sistema.

O funcionário não poderá:

- Cadastrar outros funcionários;
- Editar outros funcionários.

O funcionário poderá editar seus próprios dados.

### RF FUNC-06 - Ativar e Desativar Funcionário

O sistema deverá permitir que o administrador ative ou desative funcionários.

Um funcionário desativado não poderá acessar o sistema.

A desativação não deverá excluir o cadastro do funcionário.

O administrador poderá reativar posteriormente um funcionário desativado.

---

## Regras de Negócio

### RN FUNC-01 - Permissões do Administrador

O administrador poderá:

- Inserir funcionários;
- Editar funcionários;
- Excluir funcionários;
- Ativar funcionários;
- Desativar funcionários.

### RN FUNC-02 - Permissões do Funcionário

O funcionário poderá acessar o sistema e editar seus próprios dados.

O funcionário não poderá inserir ou editar outros funcionários.

### RN FUNC-03 - Exclusão de Funcionário

Um funcionário não poderá ser excluído enquanto estiver relacionado a um aluguel ainda não concluído.

### RN FUNC-04 - Funcionário Desativado

Um funcionário desativado não poderá realizar login no sistema.

A desativação não deverá remover seu cadastro.

### RN FUNC-05 - Reativação

Um funcionário desativado poderá ser reativado pelo administrador.

### RN FUNC-06 - Conta de Acesso

O funcionário deverá possuir uma conta de acesso para utilizar o sistema como funcionário.

A conta deverá estar associada ao respectivo funcionário.

### RN FUNC-07 - Perfil

O acesso do funcionário deverá utilizar o perfil de funcionário definido pelo módulo de Autenticação.

---

## Pendências e Dúvidas

### PD FUNC-01 - Criação da Conta de Acesso

A conta de acesso do funcionário será criada automaticamente durante o cadastro do funcionário ou será criada por meio de um fluxo separado?

### PD FUNC-02 - Dados Editáveis pelo Funcionário

Quais informações o funcionário poderá alterar no próprio cadastro?

### PD FUNC-03 - Alteração do Salário

O funcionário poderá alterar o próprio salário ou essa informação deverá ser exclusiva do administrador?

### PD FUNC-04 - Exclusão e Conta de Acesso

Ao excluir um funcionário, a conta de acesso associada deverá ser excluída ou apenas desativada?

---

## Decisões Técnicas

### DT FUNC-01 - Associação entre Funcionário e Conta de Acesso

O funcionário deverá possuir uma associação com sua conta de acesso.

Essa associação permitirá identificar o funcionário autenticado no sistema e aplicar as permissões correspondentes ao seu perfil.

### DT FUNC-02 - Controle de Acesso

As permissões de acesso deverão utilizar as regras definidas pelo módulo de Autenticação.

O funcionário deverá possuir perfil de funcionário, enquanto o administrador deverá possuir perfil de administrador.

### DT FUNC-03 - Desativação

A desativação do funcionário deverá impedir seu acesso ao sistema sem remover seu cadastro.

### DT FUNC-04 - Multi-Tenancy

O funcionário deverá pertencer à empresa à qual seu cadastro está vinculado.

Um funcionário não deverá acessar ou gerenciar dados de outra empresa.

---

## Observações Técnicas

- O módulo depende do módulo [[M1 - Autenticação]].
- Funcionário e conta de acesso são conceitos relacionados, mas distintos.
- O cadastro do funcionário deverá estar associado à empresa.
- O acesso ao sistema deverá respeitar o perfil do usuário.
- A desativação deverá preservar o cadastro do funcionário.
- As restrições de exclusão deverão preservar a integridade dos aluguéis.
- As regras específicas de edição do próprio cadastro ainda precisam ser definidas.