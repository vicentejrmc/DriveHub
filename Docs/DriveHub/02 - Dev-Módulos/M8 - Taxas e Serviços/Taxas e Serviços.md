##### [[001 - Visão Geral | Voltar]]
--------

## Visão Geral

O módulo de Taxas e Serviços é responsável pelo cadastro e gerenciamento das taxas e serviços que poderão ser aplicados aos aluguéis.

Cada taxa ou serviço deverá possuir um nome, um valor e uma definição de como seu valor será aplicado.

A aplicação das taxas e serviços ocorrerá posteriormente durante o processo de aluguel.

---

## Requisitos Funcionais

### RF TAX-01 - Inserir Taxa ou Serviço

O sistema deverá permitir o cadastro de taxas e serviços.

O cadastro deverá possuir:

- Nome
- Valor
- Tipo de cobrança

O tipo de cobrança deverá indicar se o valor será:

- Fixo;
- Por dia.

### RF TAX-02 - Editar Taxa ou Serviço

O sistema deverá permitir a edição das taxas e serviços cadastrados.

### RF TAX-03 - Excluir Taxa ou Serviço

O sistema deverá permitir a exclusão de taxas e serviços.

As regras relacionadas à exclusão de uma taxa ou serviço que já tenha sido utilizado em um aluguel deverão ser definidas.

### RF TAX-04 - Visualizar Taxas e Serviços

O sistema deverá permitir a visualização das taxas e serviços cadastrados.

A listagem deverá apresentar as informações cadastradas da taxa ou serviço.

---

## Regras de Negócio

### RN TAX-01 - Identificação

Toda taxa ou serviço deverá possuir um nome.

### RN TAX-02 - Valor

Toda taxa ou serviço deverá possuir um valor.

### RN TAX-03 - Tipo de Cobrança

Toda taxa ou serviço deverá indicar se sua cobrança será:

- Fixa; ou
- Por dia.

### RN TAX-04 - Cobrança Fixa

Uma taxa ou serviço configurado como fixo deverá possuir um valor aplicado uma única vez no aluguel.

### RN TAX-05 - Cobrança por Dia

Uma taxa ou serviço configurado como cobrança por dia deverá considerar a quantidade de dias do aluguel para determinar seu valor.

### RN TAX-06 - Aplicação no Aluguel

As taxas e serviços cadastrados poderão ser aplicados durante o processo de aluguel.

---

## Pendências e Dúvidas

### PD TAX-01 - Exclusão

Uma taxa ou serviço poderá ser excluído depois de já ter sido utilizado em um aluguel?

### PD TAX-02 - Edição de Valor

Uma taxa ou serviço poderá ter seu valor alterado depois de já ter sido utilizado em aluguéis?

### PD TAX-03 - Preservação Histórica

Quando uma taxa ou serviço tiver seu valor alterado, os aluguéis anteriores deverão manter o valor que foi aplicado no momento da contratação?

### PD TAX-04 - Quantidade

Uma mesma taxa ou serviço poderá ser aplicada mais de uma vez no mesmo aluguel?

### PD TAX-05 - Cobrança por Dia

Para taxas e serviços cobrados por dia, será utilizada a quantidade de dias contratados ou a quantidade efetiva de dias até a devolução?

### PD TAX-06 - Aplicação

Uma taxa ou serviço poderá ser aplicado a qualquer aluguel ou existirá alguma restrição de acordo com o plano, veículo ou cliente?

---

## Decisões Técnicas

### DT TAX-01 - Identificação

Cada taxa ou serviço deverá possuir um identificador único.

### DT TAX-02 - Tipo de Cobrança

O tipo de cobrança deverá ser armazenado junto ao cadastro da taxa ou serviço para determinar como seu valor será calculado no aluguel.

### DT TAX-03 - Preservação do Histórico

Os valores efetivamente aplicados em um aluguel deverão ser preservados no registro do aluguel.

Alterações posteriores no cadastro da taxa ou serviço não deverão modificar valores de aluguéis já registrados.

### DT TAX-04 - Cálculo

O cálculo das taxas e serviços deverá ser realizado durante o processo de fechamento do aluguel, considerando o tipo de cobrança configurado.

---

## Observações Técnicas

- O módulo não possui dependência funcional de outro módulo para o cadastro das taxas e serviços.
- O módulo possui relação com [[M9 - Aluguéis]].
- As taxas e serviços poderão compor o valor final de um aluguel.
- O cadastro deverá distinguir cobranças fixas de cobranças por dia.
- Os valores utilizados nos aluguéis deverão ser preservados para manter o histórico da contratação.
- As regras específicas de exclusão e alteração de taxas e serviços ainda precisam ser definidas.