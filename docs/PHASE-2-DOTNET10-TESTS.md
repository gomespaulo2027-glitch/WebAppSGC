# Fase 2 — testes iniciais e preparação .NET 10 LTS

## Objetivo

Introduzir uma primeira suite de testes automatizados no núcleo da aplicação e executar o pipeline com o SDK .NET 10 LTS, mantendo os projetos legados e SQL Server sem alteração de esquema.

## Alterações desta etapa

- Adicionado o projeto `tests/SGC.ApplicationCore.Tests`, direcionado a `.NET 10`.
- Adicionados seis testes de caracterização para o serviço de clientes: encaminhamento de criação, atualização, listagem, consulta por ID, pesquisa por predicado e remoção.
- Os testes usam um repositório em memória. Não acedem à base de dados, não testam Entity Framework, não validam autenticação HTTP e não substituem testes de integração.
- O workflow passa a instalar o SDK .NET 10 e executar restore, build e testes.
- O `global.json` passa a exigir SDK 10.0.100 ou posterior dentro da mesma linha principal, com roll-forward para feature bands posteriores.

## Estratégia de migração

Esta etapa **não converte ainda os três projetos de produção para .NET 10**. É uma etapa de preparação: prova que um projeto de testes moderno consegue referenciar e caracterizar o núcleo legado, e estabelece o SDK LTS como ferramenta de CI. A migração do Web/Infrastructure continua separada porque o projeto Web depende de ASP.NET Core 2.0.5, EF Core 2.0.2 e APIs pré-endpoint-routing.

Próxima fatia de migração, após o CI:
1. Atualizar o projeto ApplicationCore para `net10.0` e manter Infrastructure/Web legados temporariamente apenas se a matriz de compatibilidade permitir; caso contrário, migrar em conjunto.
2. Atualizar EF Core SQL Server e Identity para versões alinhadas com .NET 10, sem mudar o fornecedor da base de dados.
3. Migrar pipeline ASP.NET Core 2 para endpoint routing e rever middleware/autenticação.
4. Adicionar testes de integração com base de dados efémera e testes HTTP de autorização.
5. Validar migrations existentes numa cópia da base de dados antes de qualquer atualização de produção.

## Limites e critérios de aceitação

- A branch `master` permanece intocada.
- Não alterar o fornecedor SQL Server nem migrations comerciais nesta etapa.
- O CI tem de concluir restore, build e os seis testes.
- Se a referência de um projeto `netcoreapp2.0` a partir de testes `net10.0` não for compatível, não mascarar o erro: ajustar a estratégia de testes ou antecipar a migração do núcleo, documentando a razão.
- Build verde não significa prontidão para produção.
