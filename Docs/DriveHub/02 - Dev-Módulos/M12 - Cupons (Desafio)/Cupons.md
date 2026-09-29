##### [[001 - Visão Geral | Voltar]]
--------
## Visão Geral

O módulo de Cupons é um módulo adicional do DriveHub.

O módulo é responsável pelo cadastro e gerenciamento de cupons de desconto que poderão ser utilizados nos aluguéis.

Cada cupom possuirá um valor fixo, uma data de validade e estará vinculado a um parceiro.

O sistema também deverá permitir identificar quais cupons foram utilizados, possibilitando analisar qual parceiro gera maior retorno para a locadora.

---

## Requisitos Funcionais

### RF CUP-01 - Cadastrar e Editar Cupom

O sistema deverá permitir o cadastro e a edição de cupons.

O cupom deverá possuir:

- Valor fixo
- Data de validade
- Parceiro

### RF CUP-02 - Excluir Cupom

O sistema deverá permitir a exclusão de cupons.

### RF CUP-03 - Visualizar Cupons

O sistema deverá permitir a visualização dos cupons cadastrados.

### RF CUP-04 - Utilizar Cupom no Aluguel

O sistema deverá permitir selecionar um cupom durante o cadastro de um aluguel.

Somente cupons ativos, ou seja, não expirados, poderão ser utilizados em um aluguel.

Um cliente poderá utilizar um determinado cupom apenas uma vez.

O desconto do cupom deverá ser aplicado sobre o valor total da locação.

### RF CUP-05 - Identificar Utilização dos Cupons

O sistema deverá permitir identificar quais cupons foram utilizados.

O objetivo é possibilitar a identificação do cupom mais utilizado e, consequentemente, analisar os parceiros que geram maior retorno para a locadora.

---

## Regras de Negócio

### RN CUP-01
Todo cupom deverá possuir um valor fixo.

### RN CUP-02
Todo cupom deverá possuir uma data de validade.

### RN CUP-03
Todo cupom deverá estar vinculado a um parceiro.

### RN CUP-04
Somente cupons não expirados poderão ser utilizados em um aluguel.

### RN CUP-05
Um cliente poderá utilizar o mesmo cupom apenas uma vez.

### RN CUP-06
O desconto do cupom deverá ser aplicado sobre o valor total da locação.

### RN CUP-07
A utilização do cupom deverá ser registrada para permitir a identificação dos cupons mais utilizados.

### RN CUP-08
A exclusão de um cupom não deverá comprometer o histórico dos aluguéis nos quais ele já tenha sido utilizado.

---

## Pendências e Dúvidas

### PD CUP-01 - Valor do Cupom

O valor fixo do cupom poderá ser igual a zero?

### PD CUP-02 - Valor Superior à Locação

O que deverá ocorrer quando o valor do cupom for maior que o valor total da locação?

### PD CUP-03 - Data de Validade

O cupom poderá ser utilizado na própria data de vencimento?

### PD CUP-04 - Exclusão

Um cupom já utilizado poderá ser excluído?

### PD CUP-05 - Edição

Quais informações poderão ser alteradas depois que um cupom já tiver sido utilizado?

### PD CUP-06 - Histórico

Quais informações da utilização do cupom deverão ser preservadas no aluguel?

### PD CUP-07 - Identificação do Cupom Mais Utilizado

A identificação do cupom mais utilizado será realizada por:

- Quantidade de utilizações
- Valor total de descontos concedidos
- Outro critério

---

## Decisões Técnicas

### DT CUP-01 - Relacionamento com Parceiro

Todo cupom deverá possuir relacionamento com um parceiro previamente cadastrado.

### DT CUP-02 - Utilização no Aluguel

O aluguel deverá registrar o cupom utilizado para permitir o controle de utilização e impedir que o mesmo cliente utilize novamente o mesmo cupom.

### DT CUP-03 - Preservação do Desconto

Quando um cupom for utilizado em um aluguel, as informações necessárias para preservar o desconto aplicado deverão ser registradas no aluguel.

Alterações posteriores no cadastro do cupom não deverão modificar o histórico de um aluguel já registrado.

### DT CUP-04 - Validação da Validade

A possibilidade de utilizar um cupom deverá ser validada no momento em que o cupom for aplicado ao aluguel.

---
## Observações Técnicas

- O módulo faz parte dos módulos de desafio.
- O módulo depende de Parceiros.
- O módulo possui relacionamento com Aluguéis.
- O cupom possui valor fixo.
- O cupom possui data de validade.
- O cupom pertence a um parceiro.
- O controle de utilização está relacionado ao cliente e ao aluguel.
- O histórico da utilização deverá ser preservado.
- A regra de cálculo do desconto deverá ser integrada ao cálculo final do aluguel.