# Fase 3 — migração do ApplicationCore para .NET 10

**Branch:** `modernization/phase-1-crm-core`  
**Escopo desta entrega:** apenas `src/SGC.ApplicationCore/SGC.ApplicationCore.csproj`.

## Alteração

- O projeto `SGC.ApplicationCore` passou de `netcoreapp2.0` para `net10.0`.
- Nullable e implicit usings permanecem desativados para evitar alterações implícitas no código legado durante esta primeira migração.
- Não foram alterados contratos de domínio, repositórios, entidades ou regras de negócio.

## Limites preservados

- `SGC.Infrastructure` e `SCG.UI.Web` continuam em `netcoreapp2.0` nesta etapa.
- Entity Framework Core e SQL Server não foram atualizados nem substituídos.
- Nenhuma migration de base de dados foi criada ou executada.
- A branch `master` não foi modificada.

## Validação obrigatória

O commit deve passar pelo pipeline completo: restore da solução, build da solução e execução de `SGC.ApplicationCore.Tests` em .NET 10. A referência do projeto de testes já usa `net10.0`.

Esta alteração isolada não demonstra ainda compatibilidade de runtime da aplicação Web nem da infraestrutura EF Core. Se o CI falhar, corrigir o problema antes de atualizar o próximo projeto.

## Próxima etapa condicionada

Depois do CI verde, atualizar `SGC.Infrastructure` e as dependências EF Core/SQL Server para versões compatíveis com .NET 10, preservando o fornecedor e testando o modelo e as migrations existentes. A aplicação Web permanece no legado até a infraestrutura estar estabilizada.
