# DriveHub — Revisão do Planejamento

## Objetivo

Registrar a revisão dos requisitos, regras de negócio, pendências e decisões do projeto DriveHub antes do início da implementação.

A revisão busca manter rastreabilidade entre o escopo fornecido, os módulos do sistema e as decisões tomadas durante o planejamento.

## Critérios da revisão

Para cada módulo foram separados:

- **Requisitos:** informações diretamente suportadas pelo escopo.
- **Regras de negócio:** comportamentos derivados dos requisitos.
- **Pendências e dúvidas:** pontos que o escopo não define claramente.
- **Decisões técnicas:** escolhas de implementação que não alteram o requisito de negócio.

## Status dos módulos

| Módulo | Status | Observação |
|---|---|---|
| M1 - Autenticação | Revisado | Regras principais definidas; validações específicas podem ser refinadas |
| M2 - Funcionários | Revisado | Fluxos de administrador e funcionário definidos; alguns detalhes permanecem pendentes |
| M3 - Grupos de Automóveis | Revisado | Relações com veículos e planos identificadas |
| M4 - Planos de Cobrança | Revisado | Relação com grupo e modalidades identificadas; fórmulas ainda pendentes |
| M5 - Automóveis | Revisado | Campos e restrições principais definidos |
| M6 - Clientes | Revisado | PF/PJ e relação com condutores identificadas |
| M7 - Condutores | Revisado | Campos, cliente associado e validade da CNH identificados |
| M8 - Taxas e Serviços | Revisado | Catálogo e histórico financeiro definidos conceitualmente |
| M9 - Aluguéis | Revisado — pendências relevantes | Principal ponto ainda dependente de definições financeiras |
| M10 - Configurações | Revisado | Preços de combustível e impacto no aluguel identificados |
| M11 - Parceiros | Revisado | Cadastro simples e relação com cupons definida |
| M12 - Cupons | Revisado | Regras de validade, utilização e aplicação identificadas |

## Revisões finais — M11 Parceiros

### Requisitos

- Cadastrar parceiro.
- Editar parceiro.
- O parceiro possui apenas nome.
- Não permitir excluir parceiro vinculado a cupom.
- Listar ID e nome.

### Regras de negócio

- O parceiro pertence à empresa locadora.
- A exclusão deve respeitar a existência de cupons vinculados.
- O parceiro pode estar associado a cupons.

### Pendências

- Permitir nomes duplicados?
- Permitir editar parceiro com cupons vinculados?
- Um parceiro pode possuir vários cupons?
- O que exatamente caracteriza um parceiro como “vinculado” para fins de exclusão?

### Decisão técnica

Não é necessário copiar o nome do parceiro para o aluguel, pois o parceiro não participa diretamente da composição do preço do aluguel segundo o escopo atual.

## Revisões finais — M12 Cupons

### Requisitos

- Cadastrar, editar e excluir cupons.
- Cupom possui valor fixo.
- Cupom possui data de validade.
- Cupom pertence a um parceiro.
- Apenas cupons ativos e dentro da validade podem ser utilizados em aluguel.
- Um cliente pode utilizar o cupom uma vez.
- O cupom é aplicado ao valor total do aluguel.
- Deve ser possível identificar qual cupom foi mais utilizado para apoiar a análise dos parceiros.

### Regras de negócio

- O cupom deve possuir um período/limite de validade definido.
- Um cupom expirado não pode ser aplicado a um novo aluguel.
- O uso deve ser registrado para impedir nova utilização pelo mesmo cliente.
- O vínculo com parceiro deve ser preservado.
- A utilização deve permitir futura consulta de quantidade de usos por cupom.

### Pendências

- O cupom terá um código?
- O que significa exatamente “valor fixo”?
- A data de validade inclui o próprio dia informado?
- Cupons expirados continuam cadastrados?
- Um cupom já utilizado pode ser editado?
- Um cupom já utilizado pode ser excluído?
- Como será identificado o uso único por cliente?
- O desconto pode deixar o aluguel com valor negativo?
- Em qual momento o cupom é aplicado em relação a taxas, serviços, seguro, caução e multas?
- Como será calculada exatamente a estatística de cupom mais utilizado?

## M9 — Principal ponto de atenção

O módulo de Aluguéis possui os requisitos funcionais principais definidos, porém ainda depende de decisões sobre as fórmulas financeiras.

O escopo determina que o valor considere:

- tipo do veículo;
- plano selecionado e sua taxa;
- garantia/caução fixa de R$ 1.000;
- seguro opcional;
- seguro para cliente ou terceiros;
- seguro calculado por dia;
- taxas e serviços;
- multas;
- combustível;
- atraso de devolução com multa de 10%.

O escopo não detalha todas as fórmulas necessárias. Portanto, essas definições devem permanecer como pendências até serem decididas.

## Decisões gerais consolidadas

### DG-01 — Planejamento evolutivo

O planejamento pode ser atualizado conforme novas informações forem descobertas durante a implementação.

### DG-02 — Preservação de histórico

Valores utilizados em aluguéis devem ser preservados no contexto da operação. Alterar um cadastro posteriormente não deve alterar o valor histórico de um aluguel já realizado.

Essa decisão é especialmente importante para:

- planos de cobrança;
- taxas e serviços;
- preços de combustível;
- seguros e demais valores aplicados ao aluguel.

### DG-03 — Não inventar regras

Quando o escopo não fornecer uma definição suficiente, o ponto deve permanecer como pendência.

## Conclusão da revisão

A revisão dos 12 módulos foi concluída.

O planejamento já possui:

- módulos definidos;
- requisitos principais identificados;
- dependências mapeadas;
- ordem de desenvolvimento;
- principais regras de negócio;
- decisões gerais;
- pendências registradas.

O módulo M9 continua sendo o principal ponto de atenção por concentrar as regras financeiras mais complexas.

Isso não impede o início pelos módulos anteriores, desde que decisões específicas de M9 não sejam antecipadas sem definição.

## Próxima etapa

Iniciar a implementação pelo:

**M1 - Autenticação**

A implementação deve seguir a ordem definida em `001 - Visão Geral.md` e manter as pendências registradas durante o desenvolvimento.