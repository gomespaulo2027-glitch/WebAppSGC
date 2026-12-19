# Fase 4 — Plataforma .NET 10 e EF Core 10

## Alterações desta etapa

- `SGC.Infrastructure` passa a `net10.0` e utiliza `Microsoft.EntityFrameworkCore.SqlServer` 10.0.0.
- Ferramentas e Design do EF Core são alinhados à versão 10.0.0.
- `SCG.UI.Web` passa a `net10.0`; o metapacote antigo `Microsoft.AspNetCore.All` e as ferramentas de scaffolding 2.0 foram removidos.
- O host foi actualizado para o modelo moderno `WebApplication`, com routing, autenticação, autorização, redireccionamento HTTPS e HSTS fora de Development.
- O login passa a contar falhas para lockout; política inicial: 5 falhas e 15 minutos. A política de palavra-passe passa a exigir 10 caracteres, maiúsculas, minúsculas, número e carácter não alfanumérico.
- O arranque deixa de inserir automaticamente clientes/contactos fictícios do antigo `DbInitializer`.

## Preservação da base de dados

- Mantidos os ficheiros e identificadores das migrations históricas de `ClienteContext` e `ApplicationDbContext`.
- Mantido SQL Server; não foi alterado o provider.
- Nenhuma migration foi aplicada, criada ou removida nesta etapa.
- Nenhuma base de dados foi criada, alterada ou apagada.
- A cadeia LocalDB continua a ser apenas configuração de desenvolvimento; ainda não representa a configuração de produção nem o modo multi-computador.

## Bloqueios conhecidos antes de produção

1. A migration e o snapshot gerados por EF Core 2.0.2 precisam de validação de compilação e de comparação de modelo com EF Core 10. Não gerar uma migration de baseline nem alterar a tabela `__EFMigrationsHistory` sem ensaio de upgrade e backup restaurável.
2. O registo público ainda existe. Não distribuir em produção até implementar onboarding seguro do primeiro administrador e gestão de utilizadores por administrador.
3. A revisão de lockout é uma mitigação inicial; ainda faltam rate limiting por conta/origem, revisão de cookies/headers e testes de autorização.
4. Os dois DbContexts (Identity e CRM) continuam separados; backup/restauro tem de abranger ambos de forma coordenada.
5. Os dados/modelos de negócio ainda incluem campos brasileiros (CPF, CEP, CBO). Não mapear CPF para NIF nem declarar a localização Angola concluída.
6. A configuração de publicação e as edições Individual/Empresarial ainda não estão implementadas.

## Validação necessária

O CI desta branch executa restore, build da solução e testes unitários de ApplicationCore. Um CI verde não substitui testes de integração com SQL Server, teste de upgrade de uma cópia da base de dados, revisão de segurança dinâmica nem ensaio dos instaladores.
