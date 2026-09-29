##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Automóveis é responsável pelo cadastro e gerenciamento dos automóveis da empresa.

Cada automóvel deverá estar associado a um Grupo de Automóveis.

O módulo contempla o cadastro, edição, exclusão e visualização dos automóveis, respeitando as restrições relacionadas aos aluguéis em andamento.

---

## Requisitos Funcionais

### RF AUTO-01 - Inserir Automóvel

O sistema deverá permitir o cadastro de automóveis.

O cadastro deverá possuir:

- Placa
- Marca
- Cor
- Modelo
- Tipo de combustível
- Capacidade do tanque
- Ano
- Foto
- Grupo de Automóveis

### RF AUTO-02 - Editar Automóvel

O sistema deverá permitir a edição dos dados de um automóvel.

Não deverá ser possível editar um automóvel que esteja em um aluguel ainda não concluído.

### RF AUTO-03 - Excluir Automóvel

O sistema deverá permitir a exclusão de automóveis.

Não deverá ser possível excluir um automóvel que esteja em um aluguel ainda não concluído.

### RF AUTO-04 - Visualizar Automóveis

O sistema deverá permitir a visualização dos automóveis cadastrados.

A listagem deverá apresentar:

- ID
- Placa
- Marca
- Cor
- Modelo
- Tipo de combustível

### RF AUTO-05 - Filtrar por Grupo de Automóveis

O sistema deverá permitir a visualização dos automóveis agrupados ou filtrados por Grupo de Automóveis.

---

## Regras de Negócio

### RN AUTO-01 - Grupo de Automóveis

Todo automóvel deverá estar associado a um Grupo de Automóveis.

### RN AUTO-02 - Placa

Todo automóvel deverá possuir uma placa.

### RN AUTO-03 - Restrição de Edição

Um automóvel não poderá ser editado enquanto estiver relacionado a um aluguel ainda não concluído.

### RN AUTO-04 - Restrição de Exclusão

Um automóvel não poderá ser excluído enquanto estiver relacionado a um aluguel ainda não concluído.

### RN AUTO-05 - Disponibilidade

Um automóvel deverá estar disponível para utilização em um novo aluguel somente quando não estiver indisponível por outro aluguel em andamento.

---

## Pendências e Dúvidas

### PD AUTO-01 - Formato da Placa

Qual formato de placa deverá ser aceito?

Deverá ser considerado somente o padrão atual de placas ou também o padrão anterior?

### PD AUTO-02 - Duplicidade da Placa

Não está explicitamente definido no escopo se dois automóveis poderão possuir a mesma placa.

Essa regra precisa ser definida.

### PD AUTO-03 - Tipo de Combustível

Quais tipos de combustível estarão disponíveis para seleção?

### PD AUTO-04 - Ano

Qual validação deverá ser aplicada ao ano do automóvel?

### PD AUTO-05 - Foto

O cadastro deverá exigir uma foto ou ela será opcional?

Também é necessário definir as regras relacionadas ao formato e tamanho do arquivo.

### PD AUTO-06 - Capacidade do Tanque

Qual unidade deverá ser utilizada para a capacidade do tanque?

### PD AUTO-07 - Status do Automóvel

O automóvel possuirá um status cadastral explícito, como disponível, alugado ou indisponível?

Ou a disponibilidade será determinada exclusivamente pelos aluguéis?

### PD AUTO-08 - Edição durante o Aluguel

O escopo informa que não é possível editar um automóvel enquanto estiver em um aluguel não concluído.

É necessário definir se todos os campos ficam bloqueados ou se alguns dados poderão ser alterados.

---

## Decisões Técnicas

### DT AUTO-01 - Associação com Grupo

O automóvel deverá manter uma referência ao Grupo de Automóveis ao qual pertence.

### DT AUTO-02 - Identificação

Cada automóvel deverá possuir um identificador único.

A placa deverá ser tratada como identificador cadastral do veículo, respeitando a regra de unicidade que ainda precisa ser definida.

### DT AUTO-03 - Integridade dos Aluguéis

As restrições de edição e exclusão deverão preservar a integridade dos aluguéis em andamento.

### DT AUTO-04 - Disponibilidade para Aluguel

A disponibilidade do automóvel deverá ser considerada durante o processo de criação de um aluguel.

O módulo [[M9 - Aluguéis]] deverá validar se o automóvel pode ser utilizado antes de concluir o cadastro do aluguel.

### DT AUTO-05 - Grupo de Automóveis

O Grupo de Automóveis utilizado no cadastro deverá ser um grupo existente.

---

## Observações Técnicas

- O módulo depende de [[M3 - Grupos de Automóveis]].
- O módulo possui relação com [[M4 - Planos de Cobrança]] de forma indireta, através do Grupo de Automóveis.
- O módulo possui relação com [[M9 - Aluguéis]].
- Os dados cadastrais do automóvel deverão ser preservados enquanto existirem aluguéis que dependam deles.
- As regras de disponibilidade serão utilizadas pelo módulo de [[M9 - Aluguéis]].
- As regras específicas de validação de placa, combustível, ano e foto ainda precisam ser definidas.