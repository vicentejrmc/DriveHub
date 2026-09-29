##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Planos de Cobrança é responsável pelo cadastro e gerenciamento dos planos utilizados para definir as condições de cobrança dos aluguéis.

Cada Plano de Cobrança deverá estar associado a um Grupo de Automóveis.

Os valores dos planos serão utilizados posteriormente no cálculo dos aluguéis.

---

## Requisitos Funcionais

### RF PLAN-01 - Inserir e Editar Plano de Cobrança

O sistema deverá permitir o cadastro e a edição de Planos de Cobrança.

O plano deverá estar associado a um Grupo de Automóveis.

Durante o cadastro deverá ser possível definir o Grupo de Automóveis ao qual o plano pertence.

### RF PLAN-02 - Excluir Plano de Cobrança

O sistema deverá permitir a exclusão de Planos de Cobrança.

Não deverá ser possível excluir um plano que esteja sendo utilizado em:

- Automóveis;
- Aluguéis.

### RF PLAN-03 - Visualizar Planos de Cobrança

O sistema deverá permitir a visualização dos planos cadastrados.

A listagem deverá apresentar:

- ID
- Nome
- Valores dos planos

---

## Regras de Negócio

### RN PLAN-01 - Grupo de Automóveis

Todo Plano de Cobrança deverá estar associado a um Grupo de Automóveis.

### RN PLAN-02 - Valores do Plano

Os valores definidos no Plano de Cobrança deverão ser utilizados no cálculo do valor do aluguel.

### RN PLAN-03 - Compatibilidade com o Grupo

O Plano de Cobrança deverá estar associado a um Grupo de Automóveis específico.

Durante a realização de um aluguel, o plano utilizado deverá ser compatível com o Grupo de Automóveis do veículo selecionado.

### RN PLAN-04 - Restrição de Exclusão

Um Plano de Cobrança não poderá ser excluído enquanto estiver sendo utilizado em automóveis.

### RN PLAN-05 - Restrição de Exclusão em Aluguéis

Um Plano de Cobrança não poderá ser excluído enquanto estiver sendo utilizado em aluguéis.

---

## Pendências e Dúvidas

### PD PLAN-01 - Modalidades de Plano

Quais modalidades de Plano de Cobrança deverão existir?

As modalidades identificadas durante o planejamento são:

- Plano Diário
- Plano Controlado
- Plano Livre

A definição completa das características de cada modalidade ainda precisa ser confirmada.

### PD PLAN-02 - Plano Diário

Quais informações deverão ser configuradas no Plano Diário?

Foi identificado um valor por dia, mas o escopo textual não detalha todas as regras da modalidade.

### PD PLAN-03 - Plano Controlado

Quais informações deverão ser configuradas no Plano Controlado?

Durante o planejamento foi identificado:

- Quantidade de quilômetros disponíveis;
- Valor diário;
- Valor por quilômetro excedente.

Ainda é necessário confirmar a periodicidade e as regras completas de aplicação desses valores.

### PD PLAN-04 - Plano Livre

Quais informações e regras deverão ser configuradas no Plano Livre?

O escopo textual disponível não detalha essa modalidade.

### PD PLAN-05 - Quantidade de Planos por Grupo

Um Grupo de Automóveis poderá possuir mais de um Plano de Cobrança?

### PD PLAN-06 - Modalidades por Grupo

Um Grupo de Automóveis deverá possuir todas as modalidades de Plano de Cobrança ou poderá possuir somente algumas delas?

### PD PLAN-07 - Duplicidade

Será permitido cadastrar mais de um Plano de Cobrança com a mesma modalidade para o mesmo Grupo de Automóveis?

### PD PLAN-08 - Edição

Um Plano de Cobrança poderá ser editado enquanto estiver sendo utilizado por automóveis ou aluguéis?

---

## Decisões Técnicas

### DT PLAN-01 - Associação com Grupo de Automóveis

O Plano de Cobrança deverá manter uma referência ao Grupo de Automóveis ao qual pertence.

### DT PLAN-02 - Compatibilidade no Aluguel

O módulo de Aluguéis deverá utilizar somente Planos de Cobrança compatíveis com o Grupo de Automóveis do veículo selecionado.

### DT PLAN-03 - Preservação dos Valores

Quando os valores de um Plano de Cobrança forem utilizados em um aluguel, os valores aplicados deverão ser preservados no aluguel.

Alterações posteriores no cadastro do plano não deverão modificar os valores já registrados em aluguéis existentes.

### DT PLAN-04 - Cálculo

As regras específicas de cálculo de cada modalidade deverão ser definidas antes da implementação do cálculo correspondente no módulo de Aluguéis.

---

## Observações Técnicas

- O módulo depende de [[M3 - Grupos de Automóveis]].
- O módulo possui relação com [[M5 - Automóveis]].
- O módulo possui relação com [[M9 - Aluguéis]].
- Cada plano deverá estar associado a um Grupo de Automóveis.
- Os valores e condições do plano serão utilizados no cálculo dos aluguéis.
- Os detalhes específicos de cada modalidade ainda precisam ser definidos.
- Os valores utilizados em aluguéis deverão ser preservados para manter o histórico da contratação.
- As regras de exclusão deverão preservar a integridade dos automóveis e aluguéis.