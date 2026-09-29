##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Configurações é responsável pelo gerenciamento das configurações utilizadas no funcionamento da locadora.

Neste módulo será realizada a configuração dos preços dos combustíveis utilizados no cálculo dos aluguéis.

---

## Requisitos Funcionais

### RF CONF-01 - Configurar Preços de Combustíveis

O sistema deverá permitir configurar os preços dos combustíveis.

Os preços configurados deverão estar disponíveis para utilização no cálculo dos aluguéis.

---

## Regras de Negócio

### RN CONF-01 - Preço do Combustível

O sistema deverá possuir um preço configurado para cada tipo de combustível utilizado pela locadora.

### RN CONF-02 - Utilização no Aluguel

Os preços dos combustíveis configurados deverão ser utilizados no cálculo do valor dos aluguéis.

---

## Pendências e Dúvidas

### PD CONF-01 - Tipos de Combustível

Quais tipos de combustível deverão possuir preço configurável?

A definição deverá estar alinhada aos tipos de combustível disponíveis no módulo [[M5 - Automóveis]].

### PD CONF-02 - Atualização dos Preços

Quando um preço de combustível for alterado, a alteração deverá afetar somente novos cálculos ou também aluguéis que ainda estiverem em andamento?

### PD CONF-03 - Histórico de Preços

Será necessário manter histórico dos preços de combustível utilizados nos aluguéis?

### PD CONF-04 - Forma de Cobrança

Como a diferença de combustível entre a saída e a devolução deverá ser calculada?

---

## Decisões Técnicas

### DT CONF-01 - Configuração por Tipo de Combustível

O preço deverá estar associado ao tipo de combustível correspondente.

### DT CONF-02 - Utilização no Cálculo

O módulo [[M9 - Aluguéis]] deverá utilizar os preços configurados para realizar os cálculos relacionados ao combustível.

### DT CONF-03 - Preservação Histórica

O valor de combustível efetivamente utilizado em um aluguel deverá ser preservado no histórico do aluguel.

Alterações posteriores na configuração não deverão modificar valores já registrados.

---

## Observações Técnicas

- O módulo não possui dependência funcional de outro módulo para seu cadastro.
- O módulo possui relação direta com [[M5 - Automóveis]], pois utiliza os tipos de combustível cadastrados nos veículos.
- O módulo possui relação direta com [[M9 - Aluguéis]], pois seus valores são utilizados no cálculo dos aluguéis.
- O escopo não detalha quais tipos de combustível deverão ser configurados.
- O escopo não detalha a fórmula utilizada para calcular a diferença de combustível na devolução.