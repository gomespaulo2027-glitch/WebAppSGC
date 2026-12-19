# Fase 4 — Plataforma .NET 10 e EF Core 10

## Alterações desta etapa

- `SGC.Infrastructure` passa a `net10.0` e utiliza `Microsoft.EntityFrameworkCore.SqlServer` 10.0.0.
- Ferramentas e Design do EF Core são alinhados à versão 10.0.0.
- `SCG.UI.Web` passa a `net10.0`; o metapacote antigo `Microsoft.AspNetCore.All` e as ferramentas de scaffolding 2.0 foram removidos.
- O host foi actualizado para o modelo moderno `WebApplication`, com routing, autenticação, autorização, redireccionamento HTTPS e HSTS fora de Development.
- O login conta falhas para lockout; política inicial: 5 falhas e 15 minutos. A política de palavra-passe exige 10 caracteres, maiúsculas, minúsculas, número e carácter não alfanumérico.
- A dependência transitiva `System.Security.Cryptography.Pkcs` foi fixada em 9.0.21 para evitar as versões afectadas pelos avisos de segurança identificados no restore.
- O arranque deixa de inserir automaticamente clientes/contactos fictícios do antigo `DbInitializer`.
- Foram adicionados testes HTTP com `WebApplicationFactory` para confirmar que dashboard e registos de clientes exigem autenticação e que a página de login permanece pública.

## Preservação da base de dados

- Mantidos os ficheiros e identificadores das migrations históricas de `ClienteContext` e `ApplicationDbContext`.
- Mantido SQL Server; não foi alterado o provider.
- Nenhuma migration foi aplicada, criada ou removida nesta etapa.
- Nenhuma base de dados foi criada, alterada ou apagada.
- A cadeia LocalDB continua a ser apenas configuração de desenvolvimento; ainda não representa a configuração de produção nem o modo multi-computador.

## Bloqueios conhecidos antes de produção

1. A migration e o snapshot gerados por EF Core 2.0.2 precisam de validação contra SQL Server real, incluindo aplicação numa base vazia e upgrade de uma cópia da base antiga. Não gerar uma migration de baseline nem alterar `__EFMigrationsHistory` sem ensaio e backup restaurável.
2. O registo público ainda existe. Não distribuir em produção até implementar onboarding seguro do primeiro administrador e gestão de utilizadores por administrador.
3. A revisão de lockout é uma mitigação inicial; ainda faltam rate limiting por conta/origem, revisão de cookies/headers e testes de autorização por perfil.
4. Os dois DbContexts continuam separados, embora actualmente usem a mesma `DefaultConnection`; backup/restauro deve abranger a base configurada.
5. Os dados/modelos de negócio ainda incluem campos brasileiros (CPF, CEP, CBO). Não mapear CPF para NIF nem declarar a localização Angola concluída.
6. A configuração de publicação e os instaladores Individual/Empresarial ainda não estão implementados.

## Validação necessária

O CI executa restore, build da solução, testes unitários de ApplicationCore e testes HTTP de autenticação. Estes testes HTTP não substituem integração com SQL Server, teste de upgrade de uma cópia de dados, revisão de segurança dinâmica nem ensaio dos instaladores.
