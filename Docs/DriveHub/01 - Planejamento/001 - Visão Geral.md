# DriveHub — Visão Geral

## Objetivo

O DriveHub é um sistema web para gerenciamento de uma empresa de locação de veículos.

O sistema deve contemplar cadastro e gerenciamento de empresa, funcionários, grupos de automóveis, planos de cobrança, automóveis, clientes, condutores, taxas e serviços, aluguéis, configurações, parceiros e cupons.

## Princípios do planejamento

- Requisitos devem ser mantidos separados de regras de negócio e decisões técnicas.
- Quando o material de escopo for ambíguo, a dúvida deve ser registrada em **Pendências e Dúvidas**, sem inventar uma regra.
- O planejamento é evolutivo e pode ser refinado durante a implementação.
- Valores utilizados em aluguéis devem preservar o histórico da operação, evitando que alterações posteriores no cadastro alterem aluguéis já realizados.
- O sistema deve considerar a separação dos dados entre empresas.

## Módulos

| ID | Módulo | Status |
|---|---|---|
| M1 | Autenticação | Revisado |
| M2 | Funcionários | Revisado |
| M3 | Grupos de Automóveis | Revisado |
| M4 | Planos de Cobrança | Revisado |
| M5 | Automóveis | Revisado |
| M6 | Clientes | Revisado |
| M7 | Condutores | Revisado |
| M8 | Taxas e Serviços | Revisado |
| M9 | Aluguéis | Revisado — pendências relevantes |
| M10 | Configurações | Revisado |
| M11 | Parceiros | Revisado |
| M12 | Cupons | Revisado |

## Dependências dos Módulos

As dependências abaixo representam dependências funcionais ou de dados entre os módulos do DriveHub.

Uma dependência indica que um módulo necessita de informações, entidades ou funcionalidades de outro módulo para atender aos seus requisitos.

O fato de um módulo exigir autenticação para ser acessado não caracteriza, por si só, uma dependência funcional do módulo de Autenticação.

| Módulo | Dependências |
|---|---|
| M1 - Autenticação | — |
| M2 - Funcionários | M1 - Autenticação |
| M3 - Grupos de Automóveis | — |
| M4 - Planos de Cobrança | M3 - Grupos de Automóveis |
| M5 - Automóveis | M3 - Grupos de Automóveis |
| M6 - Clientes | — |
| M7 - Condutores | M6 - Clientes |
| M8 - Taxas e Serviços | — |
| M9 - Aluguéis | M4 - Planos de Cobrança, M5 - Automóveis, M6 - Clientes, M7 - Condutores, M8 - Taxas e Serviços, M10 - Configurações |
| M10 - Configurações | — |
| M11 - Parceiros | — |
| M12 - Cupons | M9 - Aluguéis, M11 - Parceiros |

## Ordem de Desenvolvimento

1. M1 - Autenticação
2. M2 - Funcionários
3. M3 - Grupos de Automóveis
4. M6 - Clientes
5. M8 - Taxas e Serviços
6. M10 - Configurações
7. M11 - Parceiros
8. M4 - Planos de Cobrança
9. M5 - Automóveis
10. M7 - Condutores
11. M9 - Aluguéis
12. M12 - Cupons

## Pendências Gerais

### M9 — Aluguéis

É o principal módulo com detalhes de negócio ainda não totalmente definidos.

Pendências principais:

- Fórmula exata de cada modalidade de plano.
- Detalhamento da modalidade Plano Livre.
- Valores e regras dos seguros.
- Tratamento da garantia/caução de R$ 1.000.
- Fórmula relacionada ao combustível.
- Influência da quilometragem no cálculo final.
- Base exata para cálculo da multa de 10%.
- Forma de inclusão/alteração de taxas e serviços no aluguel.
- Regras completas para edição e exclusão de aluguel.

Essas pendências não devem ser preenchidas por suposição.

### M4 — Planos de Cobrança

- Detalhar todas as modalidades e seus campos.
- Confirmar regras da modalidade Plano Livre.
- Confirmar comportamento quando um plano já estiver sendo utilizado.

### M5 — Automóveis

- Formato e unicidade da placa.
- Tipos de combustível permitidos.
- Regras de ano.
- Regras para foto.
- Regras da capacidade do tanque.
- Necessidade ou não de um status explícito de disponibilidade.
- Regras para alteração de dados durante aluguel.

### M6 — Clientes

- Unicidade e validação de CPF/CNPJ.
- Regras de endereço.
- Cardinalidade da relação PF/PJ.
- Comportamento da exclusão.
- Obrigatoriedade de CNH.
- Regras para alteração de cliente com aluguel aberto.

### M7 — Condutores

- Tipo de cliente ao qual o condutor pode estar associado.
- Possibilidade de condutor sem cliente.
- Unicidade de CPF/CNH.
- Comportamento para CNH vencida.
- Possibilidade de múltiplos condutores para PJ.
- Relação entre PF e cadastro específico de condutor.

### M8 — Taxas e Serviços

- Fórmula exata para taxa/serviço cobrado por dia.
- Regra final de exclusão de uma taxa já utilizada.
- Confirmar interpretação do requisito de edição, pois o texto original contém uma referência aparentemente incorreta a automóvel.

### M10 — Configurações

- Tipos de combustível configuráveis.
- Efeito da alteração do preço sobre aluguéis em andamento.
- Necessidade de histórico dos preços.
- Fórmula de cálculo da diferença de combustível.

### M11 — Parceiros

- Regra para nomes duplicados.
- Possibilidade de editar parceiro que possui cupons.
- Quantidade de cupons permitida por parceiro.
- Definição exata de “vinculado” para a regra de exclusão.

### M12 — Cupons

- Existência e formato de um código do cupom.
- Significado exato de “valor fixo”.
- Se a data de validade inclui o próprio dia informado.
- Se cupons expirados permanecem cadastrados.
- Regras de edição/exclusão após utilização.
- Como identificar que um cliente já utilizou determinado cupom.
- Comportamento caso o desconto resulte em valor negativo.
- Ordem de aplicação do cupom em relação a taxas, serviços, seguro, caução e multas.
- Definição do critério da estatística de “cupom mais usado”.

## Decisões Gerais

### DG-01 — Planejamento evolutivo

O planejamento pode ser refinado conforme novas informações forem obtidas durante o desenvolvimento, sem considerar cada detalhe técnico como obrigatório antes do início de todo o projeto.

### DG-02 — Preservação de histórico

Valores utilizados em uma operação de aluguel devem ser preservados no próprio contexto do aluguel. Alterações posteriores nos cadastros não devem modificar o histórico financeiro de aluguéis já realizados.

### DG-03 — Ambiguidades

Quando o escopo não definir claramente uma regra, a decisão deve permanecer registrada como pendência até que seja definida. Não assumir comportamento apenas para facilitar a implementação.

## Estado Atual do Planejamento

Os 12 módulos foram revisados.

O planejamento está suficientemente estruturado para iniciar o desenvolvimento pelos módulos iniciais, enquanto as pendências específicas de M9 e de outros módulos são refinadas antes de suas respectivas implementações.

A próxima etapa é iniciar o desenvolvimento seguindo a ordem definida, começando por **M1 - Autenticação**.# DriveHub

## Visão Geral

O **DriveHub** é um sistema Web para gestão de locadoras de veículos.

O sistema tem como objetivo facilitar o gerenciamento das operações de uma locadora de veículos, abrangendo:

- Empresas;
- Funcionários;
- Grupos de Automóveis;
- Planos de Cobrança;
- Automóveis;
- Clientes;
- Condutores;
- Taxas e Serviços;
- Aluguéis;
- Configurações;
- Parceiros;
- Cupons.

O sistema também deverá realizar cálculos relacionados aos aluguéis, considerando o veículo, o plano escolhido, taxas e serviços, seguros, caução, multas, combustível e demais informações previstas nas regras de negócio.

---

## Tecnologias e Ferramentas

O projeto será desenvolvido como uma aplicação Web composta por:

- **Backend:** Web API utilizando C# e .NET 8.0
- **Frontend:** Angular
- **Banco de dados:** PostgreSQL
- **Containerização:** Docker
- **Gerenciamento do banco:** DBeaver
- **Controle de versão e acompanhamento:** GitHub
- **Planejamento e documentação:** Obsidian
- **Shell:** PowerShell 7.5
- **Runtime do frontend:** Node.js

---

## Módulos

### M1 - Autenticação

Responsável pelo registro da empresa, login, logout e controle dos perfis de acesso.

### M2 - Funcionários

Responsável pelo cadastro e gerenciamento dos funcionários da empresa.

### M3 - Grupos de Automóveis

Responsável pelo cadastro e gerenciamento dos grupos utilizados para classificar os automóveis.

### M4 - Planos de Cobrança

Responsável pelo cadastro dos planos associados aos Grupos de Automóveis e pelas condições utilizadas no cálculo dos aluguéis.

### M5 - Automóveis

Responsável pelo cadastro e gerenciamento dos automóveis da empresa.

### M6 - Clientes

Responsável pelo cadastro e gerenciamento de clientes Pessoa Física e Pessoa Jurídica.

### M7 - Condutores

Responsável pelo cadastro e gerenciamento dos condutores utilizados nos aluguéis.

### M8 - Taxas e Serviços

Responsável pelo cadastro das taxas e serviços que poderão ser aplicados aos aluguéis.

### M9 - Aluguéis

Responsável pelo processo principal de locação, incluindo cadastro, cálculo, acompanhamento e devolução dos veículos.

### M10 - Configurações

Responsável pelas configurações utilizadas no funcionamento da locadora, incluindo os preços dos combustíveis.

### M11 - Parceiros

Responsável pelo cadastro dos parceiros utilizados pelo sistema.

### M12 - Cupons

Responsável pelo cadastro e utilização de cupons de desconto.

---

## Dependências dos Módulos

As dependências abaixo representam dependências funcionais ou de dados entre os módulos do DriveHub.

Uma dependência indica que um módulo necessita de informações, entidades ou funcionalidades de outro módulo para atender aos seus requisitos.

O fato de um módulo exigir autenticação para ser acessado não caracteriza, por si só, uma dependência funcional do módulo de Autenticação.

| Módulo | Dependências |
|---|---|
| M1 - Autenticação | — |
| M2 - Funcionários | M1 - Autenticação |
| M3 - Grupos de Automóveis | — |
| M4 - Planos de Cobrança | M3 - Grupos de Automóveis |
| M5 - Automóveis | M3 - Grupos de Automóveis |
| M6 - Clientes | — |
| M7 - Condutores | M6 - Clientes |
| M8 - Taxas e Serviços | — |
| M9 - Aluguéis | M4 - Planos de Cobrança, M5 - Automóveis, M6 - Clientes, M7 - Condutores, M8 - Taxas e Serviços, M10 - Configurações |
| M10 - Configurações | — |
| M11 - Parceiros | — |
| M12 - Cupons | M9 - Aluguéis, M11 - Parceiros |

---

## Ordem Sugerida de Desenvolvimento

### Fase 1 - Fundação

1. M1 - Autenticação

### Fase 2 - Módulos Independentes e Base

2. M2 - Funcionários
3. M3 - Grupos de Automóveis
4. M6 - Clientes
5. M8 - Taxas e Serviços
6. M10 - Configurações
7. M11 - Parceiros

### Fase 3 - Módulos Dependentes

8. M4 - Planos de Cobrança
9. M5 - Automóveis
10. M7 - Condutores

### Fase 4 - Operação Principal

11. M9 - Aluguéis

### Fase 5 - Funcionalidades de Desafio

12. M12 - Cupons

> A ordem de desenvolvimento é uma orientação inicial e poderá ser ajustada conforme novas dependências, regras de negócio ou decisões de arquitetura forem identificadas durante o projeto.

---

## Decisões Gerais do Projeto

### DG-01 - Planejamento Evolutivo

O planejamento será atualizado conforme novas informações, regras de negócio e decisões forem identificadas durante o desenvolvimento.

Nem todas as decisões técnicas precisam ser definidas antes do início da implementação.

### DG-02 - Preservação do Histórico

Valores efetivamente utilizados em aluguéis deverão ser preservados no registro do aluguel.

Alterações posteriores em cadastros ou configurações não deverão modificar valores históricos já registrados.

Essa regra deverá ser aplicada, conforme necessário, a:

- Planos de Cobrança;
- Taxas e Serviços;
- Combustíveis;
- Seguros;
- Demais valores utilizados no cálculo do aluguel.

### DG-03 - Requisitos Ambíguos

Quando o escopo não definir claramente uma regra, a decisão deverá permanecer registrada em **Pendências e Dúvidas** até que seja definida.

Não deverão ser criadas regras de negócio apenas por suposição.

---

## Documentação dos Módulos

Os detalhes de cada módulo estão organizados nas respectivas pastas:

- [[M1 - Autenticação]]
- [[M2 - Funcionários]]
- [[M3 - Grupos de Automóveis]]
- [[M4 - Planos de Cobrança]]
- [[M5 - Automóveis]]
- [[M6 - Clientes]]
- [[M7 - Condutores]]
- [[M8 - Taxas e Serviços]]
- [[M9 - Aluguéis]]
- [[M10 - Configurações]]
- [[M11 - Parceiros]]
- [[M12 - Cupons]]