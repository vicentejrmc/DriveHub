# ADR-001: Validação Matemática do CNPJ (Módulo 11)

## Data
26 de outubro de 2026

## Status
✅ Aceito

## Contexto
Durante a implementação dos testes unitários para o Value Object `Cnpj`, identificamos que a validação inicial verificava apenas:
- Se o CNPJ não estava vazio
- Se possuía 14 dígitos após limpeza de caracteres especiais

No entanto, **ter 14 dígitos não garante que um CNPJ seja matematicamente válido**. CNPJs reais possuem um algoritmo de validação (Módulo 11) baseado nos dois últimos dígitos verificadores.

Além disso, existem CNPJs que passam no cálculo matemático, mas são oficialmente inválidos (sequências homogêneas como `11.111.111/1111-11`).

## Decisão
Refatorar o Value Object `Cnpj` para implementar:
1. **Algoritmo Módulo 11** para validação dos dígitos verificadores
2. **Rejeição de sequências homogêneas** (todos os dígitos iguais)

## Alternativas Consideradas
1. **Manter apenas validação de tamanho** - Rejeitado: não garante validade real
2. **Validar apenas via API da Receita Federal** - Rejeitado: dependência externa, lento, custo
3. **Implementar validação completa no backend** - ✅ Escolhido: rápido, confiável, sem dependências

## Consequências

### Positivas
- ✅ Integridade de dados: apenas CNPJs reais são persistidos
- ✅ Segurança: backend não confia em validações de frontend
- ✅ Performance: validação instantânea, sem chamadas externas
- ✅ Reutilização: VO pronto para outros projetos

### Negativas
- ⚠️ Complexidade aumentada no Value Object
- ⚠️ Necessidade de manter algoritmo atualizado caso a Receita mude as regras

## Impacto nos Testes
- Adicionados testes para CNPJs matematicamente inválidos
- Adicionados testes para sequências homogêneas
- Cobertura completa das regras de negócio

## Referências
- Algoritmo oficial de validação de CNPJ (Receita Federal)
- Padrão de Value Objects (Domain-Driven Design)