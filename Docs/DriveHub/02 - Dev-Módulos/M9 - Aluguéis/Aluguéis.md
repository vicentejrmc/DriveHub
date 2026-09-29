##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Aluguéis é responsável pelo registro, gerenciamento e devolução dos veículos alugados.

O módulo reúne informações do cliente, condutor, veículo e Plano de Cobrança, além das datas do aluguel, seguro, taxas e demais valores necessários para determinar o preço da locação.

O módulo também é responsável pelo processo de devolução do veículo e pelo cálculo do valor final do aluguel.

---

## Requisitos Funcionais

### RF ALUG-01 - Cadastrar Aluguel

O sistema deverá permitir o cadastro de um aluguel.

O cadastro deverá permitir informar:

- Cliente;
- Condutor;
- Plano de Cobrança;
- Veículo;
- Data de saída;
- Data prevista de retorno;
- Seguro, quando selecionado.

### RF ALUG-02 - Cliente Pessoa Jurídica

Quando o cliente selecionado for uma Pessoa Jurídica, deverá existir um condutor Pessoa Física relacionado para realizar o aluguel.

### RF ALUG-03 - Selecionar Plano de Cobrança

O aluguel deverá possuir um Plano de Cobrança selecionado.

O plano deverá ser compatível com o Grupo de Automóveis do veículo selecionado.

### RF ALUG-04 - Selecionar Veículo

O aluguel deverá possuir um veículo selecionado.

O sistema deverá verificar se o veículo está disponível antes de concluir o aluguel.

### RF ALUG-05 - Informar Datas

O aluguel deverá possuir:

- Data de saída;
- Data prevista de retorno.

### RF ALUG-06 - Seguro

O sistema deverá permitir informar um seguro quando essa opção for selecionada.

O seguro poderá ser:

- Seguro para o Cliente;
- Seguro para Terceiros.

O seguro deverá ser calculado por dia.

### RF ALUG-07 - Calcular Preço da Locação

O preço da locação deverá considerar:

- Tipo do veículo;
- Plano selecionado e sua respectiva taxa;
- Caução de R$ 1.000;
- Seguro, quando selecionado.

### RF ALUG-08 - Editar Aluguel

O sistema deverá permitir a edição de um aluguel que ainda não tenha sido concluído.

Não deverá ser possível editar um aluguel já concluído.

### RF ALUG-09 - Excluir Aluguel

O sistema deverá permitir a exclusão de um aluguel.

Não deverá ser possível excluir um aluguel ainda não concluído.

### RF ALUG-10 - Visualizar Aluguéis

O sistema deverá permitir a visualização dos aluguéis cadastrados.

A listagem deverá apresentar:

- ID;
- Nome do Condutor;
- Veículo selecionado;
- Plano selecionado;
- Data de saída;
- Data prevista de retorno;
- Valor total.

### RF ALUG-11 - Realizar Devolução

O sistema deverá permitir registrar a devolução de um aluguel.

Na devolução deverão ser informados ou avaliados:

- Data de devolução;
- Quilometragem rodada;
- Combustível no tanque.

### RF ALUG-12 - Calcular Multa por Atraso

Caso a devolução seja realizada após a data prevista de retorno, deverá ser aplicada uma multa correspondente a 10% do valor.

### RF ALUG-13 - Calcular Valor Final

Após a devolução, o sistema deverá calcular o preço final do aluguel.

O preço final deverá ser composto por:

- Preço da locação;
- Taxas e serviços;
- Multas.

---

## Regras de Negócio

### RN ALUG-01 - Veículo Disponível

Um veículo somente poderá ser utilizado em um novo aluguel se estiver disponível.

### RN ALUG-02 - Documentação

Os documentos necessários deverão estar em dia para que o aluguel possa ser realizado.

### RN ALUG-03 - Cliente Pessoa Jurídica

Um cliente Pessoa Jurídica deverá possuir um condutor Pessoa Física relacionado para realizar um aluguel.

### RN ALUG-04 - Compatibilidade do Plano

O Plano de Cobrança selecionado deverá ser compatível com o Grupo de Automóveis do veículo.

### RN ALUG-05 - Caução

O valor da garantia/caução será de R$ 1.000.

### RN ALUG-06 - Seguro

O seguro, quando selecionado, será calculado por dia.

### RN ALUG-07 - Aluguel Concluído

Um aluguel concluído não poderá ser editado.

### RN ALUG-08 - Exclusão

Um aluguel ainda não concluído não poderá ser excluído.

### RN ALUG-09 - Atraso na Devolução

Quando a devolução ocorrer após a data prevista de retorno, deverá ser aplicada uma multa de 10% do valor.

### RN ALUG-10 - Valor Final

O valor final do aluguel deverá considerar o preço da locação, as taxas e serviços e as multas.

---

## Pendências e Dúvidas

### PD ALUG-01 - Definição de Aluguel Concluído

Quais condições determinam que um aluguel está concluído?

A devolução registrada será suficiente para alterar o estado do aluguel para concluído?

### PD ALUG-02 - Data de Devolução

A data de devolução será informada manualmente pelo funcionário ou deverá utilizar a data atual do sistema?

### PD ALUG-03 - Cálculo dos Dias

Como deverá ser calculada a quantidade de dias do aluguel?

Deverá considerar dias corridos entre a saída e a devolução ou alguma regra específica de diária?

### PD ALUG-04 - Planos de Cobrança

Como cada modalidade de Plano de Cobrança deverá calcular o preço da locação?

Essa definição depende das regras pendentes do módulo [[M4 - Planos de Cobrança]].

### PD ALUG-05 - Seguro

Quais serão os valores dos seguros:

- Seguro para o Cliente;
- Seguro para Terceiros?

O escopo informa que o seguro é calculado por dia, mas não informa seus valores.

### PD ALUG-06 - Caução

O valor de R$ 1.000 deverá fazer parte do valor total do aluguel ou deverá ser tratado somente como garantia financeira?

### PD ALUG-07 - Combustível

Como a diferença de combustível entre a saída e a devolução deverá ser calculada?

Essa regra dependerá também dos preços definidos em [[M10 - Configurações]].

### PD ALUG-08 - Quilometragem

Como a quilometragem rodada deverá influenciar o preço final?

Essa regra poderá depender da modalidade do Plano de Cobrança.

### PD ALUG-09 - Taxas e Serviços

Como as taxas e serviços selecionados durante o aluguel deverão ser registrados?

### PD ALUG-10 - Multa

Os 10% da multa por atraso deverão ser calculados sobre:

- preço da locação;
- valor total do aluguel;
- ou outro valor definido pela regra de negócio?

### PD ALUG-11 - Edição

Quais informações poderão ser alteradas enquanto o aluguel estiver em andamento?

### PD ALUG-12 - Exclusão

A exclusão de um aluguel ainda não concluído é permitida pelo requisito, mas é necessário definir se haverá alguma condição adicional para essa operação.

---

## Decisões Técnicas

### DT ALUG-01 - Estado do Aluguel

O aluguel deverá possuir um estado que permita identificar, no mínimo, se ele está em andamento ou concluído.

### DT ALUG-02 - Histórico de Valores

Os valores efetivamente utilizados no aluguel deverão ser preservados.

Alterações posteriores nos cadastros de Planos de Cobrança, Taxas e Serviços ou outras configurações não deverão alterar os valores históricos do aluguel.

### DT ALUG-03 - Disponibilidade do Veículo

A disponibilidade do veículo deverá ser validada antes da criação do aluguel.

### DT ALUG-04 - Integridade

O sistema deverá impedir operações que comprometam a integridade de um aluguel em andamento ou já concluído.

### DT ALUG-05 - Cálculo

As regras de cálculo deverão ser separadas conforme a responsabilidade de cada componente:

- Plano de Cobrança;
- Seguro;
- Taxas e Serviços;
- Combustível;
- Multas.

### DT ALUG-06 - Devolução

A devolução deverá atualizar o estado do aluguel e registrar as informações utilizadas para calcular o valor final.

---

## Observações Técnicas

- O módulo depende de [[M4 - Planos de Cobrança]].
- O módulo depende de [[M5 - Automóveis]].
- O módulo depende de [[M6 - Clientes]].
- O módulo depende de [[M7 - Condutores]].
- O módulo depende de [[M8 - Taxas e Serviços]].
- O módulo depende de [[M10 - Configurações]].
- O aluguel é o principal ponto de integração entre esses módulos.
- A disponibilidade do veículo deverá ser validada antes da realização do aluguel.
- A documentação necessária deverá ser validada antes da realização do aluguel.
- A devolução será responsável pelo fechamento do aluguel e pelo cálculo do valor final.
- As regras detalhadas de cálculo ainda dependem das definições dos módulos relacionados.