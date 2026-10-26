# ADR-002: WebApplicationFactory Específica vs Genérica

## Data
26 de outubro de 2026

## Status
✅ Aceito

## Contexto
Durante a implementação dos testes de integração, avaliamos criar uma classe base genérica (`WebApplicationFactoryBase<TContext>`) que pudesse ser reutilizada em múltiplos projetos.

## Decisão
Optamos por manter a implementação específica (`DriveHubWebApplicationFactory`) em vez de criar uma abstração genérica.

## Alternativas Consideradas
1. **Implementação genérica com generics** - Rejeitado: over-engineering para o momento atual
2. **Implementação específica para DriveHub** - ✅ Escolhido: simples, direto, atende ao problema

## Justificativa
- **YAGNI (You Aren't Gonna Need It):** Não há múltiplos projetos no momento
- **Clareza > Abstração Prematura:** Código específico é mais fácil de ler
- **Reutilização Trivial:** Padrão genérico é facilmente encontrado na comunidade quando necessário
- **Princípio da Responsabilidade Única:** Cada projeto terá suas particularidades

## Consequências

### Positivas
- ✅ Código mais simples e direto
- ✅ Menos camadas de abstração
- ✅ Fácil de entender para novos desenvolvedores

### Negativas
- ⚠️ Se houver múltiplos projetos no futuro, será necessário duplicar ou refatorar

## Estratégia de Migração Futura
Se no futuro houver necessidade de reutilização em múltiplos projetos:
1. Extrair a lógica comum para uma classe base genérica
2. Criar subclasses específicas para cada projeto
3. Custo de refatoração: baixo (30-60 minutos)

## Referências
- Martin Fowler - "YAGNI" (You Aren't Gonna Need It)
- Microsoft Docs - Integration tests in ASP.NET Core