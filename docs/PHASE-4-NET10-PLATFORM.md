# Fase 4 — Plataforma .NET 10 e EF Core 10

## Alterações desta etapa

- `SGC.Infrastructure` passa a `net10.0` e utiliza `Microsoft.EntityFrameworkCore.SqlServer` 10.0.16.
- Ferramentas e Design do EF Core são alinhados à versão 10.0.16.
- `SCG.UI.Web` passa a `net10.0`; o metapacote antigo `Microsoft.AspNetCore.All` e as ferramentas de scaffolding 2.0 foram removidos.
- O host foi actualizado para o modelo moderno `WebApplication`, com routing, autenticação, autorização, redireccionamento HTTPS e HSTS fora de Development.
- O login conta falhas para lockout; política inicial: 5 falhas e 15 minutos. A política de palavra-passe exige 10 caracteres, maiúsculas, minúsculas, número e carácter não alfanumérico.
- A dependência transitiva `System.Security.Cryptography.Pkcs` foi fixada em 10.0.13 para evitar versões afectadas pelos avisos de segurança identificados no restore.
- O arranque deixa de inserir automaticamente clientes/contactos fictícios do antigo `DbInitializer`.
- Foram adicionados testes HTTP com `WebApplicationFactory` para confirmar que dashboard e registos de clientes exigem autenticação e que a página de login permanece pública.
- O registo e a confirmação de conta externa estão limitados a Development; em Production os endpoints devolvem 404 e o link não é apresentado na página de login.
- Foi criado um teste isolado com SQL Server 2022 para executar as duas cadeias históricas de migrations.

## Preservação da base de dados

- Mantidos os ficheiros e identificadores das migrations históricas de `ClienteContext` e `ApplicationDbContext`.
- Mantido SQL Server; não foi alterado o provider.
- Nenhuma migration foi aplicada a dados de utilizadores, criada para produção ou removida nesta etapa.
- Nenhuma base de dados de utilizador foi criada, alterada ou apagada.
- O teste SQL Server usa uma base descartável e não contém dados de clientes reais.

## Resultado da validação SQL Server

O primeiro ensaio revelou `PendingModelChangesWarning` no `ApplicationDbContext`: o modelo Identity actual difere do snapshot histórico de EF Core 2.0.2. O teste foi ajustado para suprimir esse aviso apenas na base descartável, de modo a testar separadamente se as operações das migrations antigas ainda podem ser executadas. O teste regista o drift do Identity e mantém uma asserção explícita para que o aviso não desapareça inadvertidamente.

**Bloqueio de produção:** a supressão existe exclusivamente no teste. Não suprimir o aviso na aplicação nem aplicar migrations em clientes. Antes de uma actualização real, comparar o modelo Identity actual, o snapshot e o esquema de uma cópia da base antiga; gerar e rever uma migration incremental apenas para as diferenças confirmadas. O modelo CRM também é medido e reportado no teste.

## Outros bloqueios antes de produção

1. Testar upgrade de uma cópia real da base legada, além da aplicação numa base vazia.
2. Implementar onboarding seguro do primeiro administrador e gestão de utilizadores por administrador.
3. Completar autorização por perfil, rate limiting, headers de segurança, configuração de cookies e testes dinâmicos.
4. Os dois DbContexts continuam separados, embora actualmente usem a mesma `DefaultConnection`; backup/restauro deve abranger a base configurada.
5. Os dados/modelos de negócio ainda incluem campos brasileiros (CPF, CEP, CBO). Não mapear CPF para NIF nem declarar a localização Angola concluída.
6. A configuração de publicação e os instaladores Individual/Empresarial ainda não estão implementados.

## Validação necessária

O CI executa restore, build da solução, testes unitários de ApplicationCore e testes HTTP de autenticação. O workflow SQL Server valida a execução das migrations históricas numa base descartável. Estes testes não substituem upgrade de uma cópia de produção, revisão de segurança dinâmica nem ensaio dos instaladores.
