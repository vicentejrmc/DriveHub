##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Grupos de Automóveis é responsável pelo cadastro e gerenciamento dos grupos de automóveis da empresa.

Os grupos serão utilizados para classificar os automóveis e estarão relacionados aos planos de cobrança.

Exemplos de grupos:

- Caminhonete
- Utilitário
- Esportivo
- Adaptado para PCD

---

## Requisitos Funcionais

### RF GRP-01 - Inserir e Editar Grupo de Automóveis

O sistema deverá permitir o cadastro e a edição de Grupos de Automóveis.

O cadastro deverá possuir:

- Nome do Grupo de Automóveis

### RF GRP-02 - Excluir Grupo de Automóveis

O sistema deverá permitir a exclusão de Grupos de Automóveis.

Não deverá ser possível excluir um grupo que esteja sendo utilizado:

- Em automóveis;
- Em planos de cobrança.

### RF GRP-03 - Visualizar Grupos de Automóveis

O sistema deverá permitir a visualização dos grupos cadastrados.

A listagem deverá apresentar:

- ID
- Nome
- Valores dos planos

---

## Regras de Negócio

### RN GRP-01 - Nome do Grupo

Todo Grupo de Automóveis deverá possuir um nome.

### RN GRP-02 - Utilização em Automóveis

Um Grupo de Automóveis poderá ser utilizado para classificar automóveis cadastrados.

### RN GRP-03 - Utilização em Planos de Cobrança

Um Grupo de Automóveis poderá ser utilizado nos Planos de Cobrança.

### RN GRP-04 - Restrição de Exclusão

Um Grupo de Automóveis não poderá ser excluído enquanto estiver sendo utilizado em automóveis.

### RN GRP-05 - Restrição de Exclusão em Planos

Um Grupo de Automóveis não poderá ser excluído enquanto estiver sendo utilizado em Planos de Cobrança.

---

## Pendências e Dúvidas

### PD GRP-01 - Conceito de "Utilizado"

O escopo informa que um grupo não poderá ser excluído quando estiver sendo utilizado em automóveis ou planos de cobrança.

Ainda é necessário definir exatamente quais situações caracterizam essa utilização para fins da regra de exclusão.

### PD GRP-02 - Edição do Grupo

Um Grupo de Automóveis poderá ter seu nome alterado enquanto estiver sendo utilizado por automóveis ou planos de cobrança?

### PD GRP-03 - Duplicidade

Será permitido cadastrar dois Grupos de Automóveis com o mesmo nome?

### PD GRP-04 - Quantidade de Planos

Um Grupo de Automóveis poderá possuir mais de um Plano de Cobrança?

### PD GRP-05 - Modalidades de Plano

Quais modalidades de Plano de Cobrança estarão disponíveis para cada Grupo de Automóveis?

Essa definição será detalhada no módulo [[M4 - Planos de Cobrança]].

---

## Decisões Técnicas

### DT GRP-01 - Identificação

Cada Grupo de Automóveis deverá possuir um identificador único.

### DT GRP-02 - Integridade dos Relacionamentos

As regras de exclusão deverão impedir a remoção de um grupo enquanto sua utilização em automóveis ou planos de cobrança impedir a exclusão.

### DT GRP-03 - Relação com Planos de Cobrança

A definição dos valores e condições dos Planos de Cobrança será tratada no módulo [[M4 - Planos de Cobrança]].

O Grupo de Automóveis deverá ser utilizado como referência para essas configurações.

---

## Observações Técnicas

- O módulo não depende de outro módulo funcional.
- O módulo possui relação com [[M4 - Planos de Cobrança]].
- O módulo possui relação com [[M5 - Automóveis]].
- O nome do grupo é o único dado cadastral explicitamente definido pelo escopo.
- As regras específicas dos Planos de Cobrança serão definidas no módulo correspondente.
- A regra de exclusão deverá preservar a integridade dos dados relacionados ao grupo.