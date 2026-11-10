# ADR-003: Escopo da Cobertura de Código

## Status
✅ M1-Autenticação
✅ Aceito

## Contexto
A meta da issue era >75% de cobertura no módulo de autenticação. A medição inicial
apontou 61,6% de linhas, puxada para baixo por código sem regra de negócio.

## Decisão
- **Excluir** as migrations do cálculo (código gerado pelo EF Core, testado
  indiretamente pelo próprio uso do banco nos testes de integração).
- **Manter** os DTOs no cálculo, pois contêm anotações de validação e mensagens
  de erro que compõem o contrato consumido pelo Frontend.

## Justificativa
A exclusão de código gerado é prática consolidada e não mascara risco.
Já excluir DTOs com validação esconderia da métrica um comportamento que o
cliente da API realmente observa.

## Resultado
Cobertura de linhas: 95,6% | Blocos: 94% (com DTOs incluídos, valor a confirmar).