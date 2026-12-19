# WebAppSGC — Plano de recuperação de build e modernização incremental

**Estado:** plano técnico; não foi executado build nesta etapa.

## 1. Estado confirmado dos projetos

Os três ficheiros de projeto apontam para `netcoreapp2.0`.

- `SCG.UI.Web.csproj`: SDK Web; `Microsoft.AspNetCore.All 2.0.5`; EF Tools 2.0.2; Web CodeGeneration 2.0.2; DotNetCliToolReference antigos; referências aos dois projetos internos.
- `SGC.ApplicationCore.csproj`: SDK .NET, sem pacotes declarados, target `netcoreapp2.0`.
- `SGC.Infrastructure.csproj`: target `netcoreapp2.0`; SQL Server EF Core 2.0.2 e EF Tools 2.0.2; referência ao ApplicationCore.
- `Startup.cs`: regista Identity e os dois DbContexts em SQL Server, mas não compõe os serviços de clientes/contactos identificados na camada ApplicationCore.
- `Startup.cs` usa APIs antigas, incluindo `IHostingEnvironment`, `UseMvc`, `UseBrowserLink` e páginas de erro antigas.

## 2. Bloqueio de execução atual

O ambiente de execução remoto disponível nesta sessão não tem o SDK .NET instalado. A tentativa de instalar o SDK antigo terminou sem uma instalação utilizável. O ambiente Daytona apareceu sem ligação ativa e não foi possível executar comandos nele.

Por isso:
- Não existe resultado de `dotnet restore`.
- Não existe resultado de `dotnet build`.
- Não existe resultado de testes.
- Não se deve criar um workflow CI que marque o build como verde sem validar primeiro um ambiente e uma cadeia de ferramentas reais.

## 3. Estratégia de recuperação

### Etapa A — preservar o baseline
1. Manter `master` sem alterações.
2. Trabalhar exclusivamente em `modernization/phase-0-baseline` até existir branch de implementação dedicada.
3. Arquivar o commit-base e as migrações existentes.
4. Não executar migrações contra uma base de dados real.

### Etapa B — reproduzir o build legado
1. Usar um ambiente isolado Windows ou Linux com SDK compatível com .NET Core 2.0.
2. Restaurar pacotes sem alterar versões.
3. Executar build da solução.
4. Registar erros e avisos por projeto.
5. Confirmar se o ficheiro da solução está na raiz ou em subdiretório antes de escrever scripts CI.
6. Guardar logs e versão exata do SDK, sistema operativo e origem dos pacotes.

O objetivo não é manter .NET Core 2.0 em produção; é saber o que o código antigo realmente faz e separar erros preexistentes de erros introduzidos pela migração.

### Etapa C — modernizar em incrementos pequenos
1. Criar uma branch específica para a atualização do target framework.
2. Escolher uma versão LTS suportada no momento da execução (direção atual: .NET 10 LTS, sujeita a confirmação no ambiente de build).
3. Atualizar primeiro o projeto de domínio e compilar.
4. Atualizar a infraestrutura/EF Core e compilar, preservando inicialmente SQL Server.
5. Atualizar a camada web e migrar o pipeline Startup/Program e Identity.
6. Substituir APIs e bibliotecas obsoletas uma a uma.
7. Só depois introduzir testes automatizados e pipeline CI.
8. Não combinar upgrade de framework com migração de provider de base de dados no mesmo commit.

### Etapa D — validar persistência e migração
1. Obter backup nativo de uma base real (se existir) e testar o restauro.
2. Comparar esquema real com as migrações versionadas.
3. Testar atualização do esquema numa cópia isolada.
4. Definir e testar migração para SQLite (Individual) e provider de servidor (Empresarial) somente após prova de compatibilidade.
5. Validar contagens, relações, índices, caracteres, NIF e números de telefone.
6. Manter rollback e cópia original imutável.

## 4. Primeira cobertura de testes a criar

- Domain: criação de cliente, normalização de dados, validação e deteção de duplicados.
- Persistence: CRUD, relações e integridade referencial.
- Identity: primeiro administrador, login, lockout, logout, recuperação e permissões.
- Authorization: utilizador sem permissão não acede a ações administrativas.
- Web: validação server-side, antiforgery, respostas de erro e pesquisa.
- Backup: cópia, integridade e restauro completo.
- Deployment: instalação Individual sem internet e acesso Empresarial na LAN.

## 5. Decisões técnicas que não serão tomadas por antecipação

- Trocar SQL Server por SQLite/PostgreSQL antes de medir o custo de migração.
- Reescrever todo o domínio antes de identificar código reutilizável.
- Escolher WPF/WebView2 ou outra shell sem validar integração, instalação, atualizações e suporte no Windows-alvo.
- Ativar registo público de utilizadores numa instalação comercial.
- Definir regras de NIF com base em suposições.
- Declarar compatibilidade com Windows 10/11 sem testes de instalação.

## 6. Critério para sair da Fase 0

A Fase 0 só fica concluída quando houver:
- Build reproduzível com SDK e ambiente registados.
- Inventário completo de migrações e repositórios/providers efetivamente utilizados.
- Estratégia de backup/restauro testada.
- Modelo de dados alvo e migração reversível documentados.
- Auditoria de autenticação/autorização e correções prioritárias implementadas/testadas.
- Branch de implementação criada a partir de baseline aprovada.
