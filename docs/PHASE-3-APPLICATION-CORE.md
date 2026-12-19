# Fase 3 — migração do ApplicationCore para .NET 10

**Branch:** `modernization/phase-1-crm-core`  
**Escopo:** `src/SGC.ApplicationCore/SGC.ApplicationCore.csproj` e a compatibilidade entre projetos.

## Alteração

- O `SGC.ApplicationCore` passou a compilar para `netstandard2.0` e `net10.0` (`TargetFrameworks`).
- `netstandard2.0` mantém a referência compatível com os consumidores ainda em `netcoreapp2.0` durante a migração faseada.
- `net10.0` é utilizado pelos testes automatizados e prepara a camada para os projetos modernos.
- Nullable e implicit usings permanecem desactivados para evitar alterações implícitas no código legado.
- Não foram alterados contratos, entidades, repositórios ou regras de negócio.

## Limites preservados

- `SGC.Infrastructure` e `SCG.UI.Web` continuam temporariamente em `netcoreapp2.0` até às respectivas fases de migração.
- Entity Framework Core e SQL Server ainda não foram actualizados nesta fase.
- Nenhuma migration foi criada, removida ou executada e nenhuma base de dados foi alterada.
- A branch `master` não foi modificada.

## Validação

O primeiro CI da migração exclusivamente para `net10.0` falhou durante o restore (`NU1201`), porque Infrastructure e Web ainda apontavam para `netcoreapp2.0`. A multi-targeting acima corrige essa incompatibilidade estrutural. O commit só será considerado validado depois de restore, build e testes passarem no pipeline.

## Próxima etapa condicionada

Com o CI verde, actualizar `SGC.Infrastructure` e EF Core/SQL Server de forma compatível com .NET 10, preservando o provider SQL Server e as migrations existentes. Não aplicar migrations em bases de dados reais durante a modernização.
