# WebAppSGC — Fase 0: baseline técnico

**Estado:** auditoria estática inicial  
**Branch:** `modernization/phase-0-baseline`  
**Commit-base:** `0916074bd551aa8ae7d451ec0038b90076d23d53`  
**Data da inspeção:** 2026-12-19

## 1. Objetivo e limites desta baseline

Esta documentação regista o estado observado no código antes de alterações funcionais. A inspeção foi feita aos ficheiros e à árvore do repositório. **Não equivale a uma compilação, execução, teste de segurança, teste de interface ou validação de migração de dados.** Nenhum destes testes foi declarado como concluído.

A branch de trabalho foi criada a partir do SHA acima. A branch `master` não foi modificada.

## 2. Estrutura confirmada

A solução contém três projetos, organizados sob `src/`:

- `src/SCG.UI.Web` — ASP.NET Core MVC, controllers, views, Identity e configuração web.
- `src/SGC.ApplicationCore` — entidades, interfaces e serviços de aplicação.
- `src/SGC.Infrastructure` — Entity Framework Core, contextos, mapeamentos e repositórios.

A solução é `SGC.sln`. A árvore inspecionada contém 191 entradas. Não foi identificado um projeto de testes na árvore analisada.

## 3. Stack e dependências observadas

- Os três projetos apontam para `netcoreapp2.0`.
- O projeto web referencia `Microsoft.AspNetCore.All 2.0.5` e ferramentas EF Core 2.0.2.
- A infraestrutura referencia `Microsoft.EntityFrameworkCore.SqlServer 2.0.2` e ferramentas EF Core 2.0.2.
- A interface usa Bootstrap 3.3.7 e jQuery 2.2.0, com dependências antigas e referências a CDN com fallback local.

Isto confirma uma base tecnológica antiga que exige modernização planeada. Não se deve atualizar todos os pacotes de uma só vez: primeiro é necessário estabelecer build reproduzível e identificar APIs incompatíveis.

## 4. Persistência e identidade

Foram observados dois DbContexts:

- `ApplicationDbContext`, derivado de `IdentityDbContext<ApplicationUser>`, para identidade/autenticação.
- `ClienteContext`, para dados comerciais, com entidades `Cliente`, `Contato`, `Endereco`, `Profissao` e relações.

A configuração apresentada em `appsettings.json` usa SQL Server LocalDB (`(localdb)\\mssqllocaldb`) e a base `BdSGC`. O `Startup.cs` configura ambos os contextos com SQL Server.

**Decisão de migração ainda em aberto:** preservar inicialmente o provider SQL Server durante a recuperação do build e o levantamento do esquema. Só depois comparar SQLite para a edição Individual e PostgreSQL/SQL Server para a edição Empresarial. Não se deve trocar o provider antes de conhecer as migrações, os dados reais, as consultas e as limitações de compatibilidade. SQLite não será partilhado diretamente como ficheiro numa pasta de rede para múltiplos PCs.

## 5. Domínio e lógica de negócio observados

Entidades confirmadas:

- `Cliente`: `ClienteId`, `Nome`, `CPF`, contactos, endereço e profissões.
- `Contato`: nome, telefone, email e relação com cliente.
- `Endereco`: logradouro, bairro, CEP e referência.
- Também existem `Profissao`, `ProfissaoCliente` e `Menu`.

Os serviços `ClienteService` e `ContatoService` delegam operações nos repositórios e contêm comentários TODO para regras de negócio. A infraestrutura contém repositórios EF genéricos e específicos. Foram também encontrados ficheiros chamados `DapperRepository` e `NHRepository`; a sua utilização efetiva ainda precisa de ser provada antes de serem mantidos ou removidos.

O mapeamento de `Cliente` exige `CPF` como `varchar(11)`. Para Angola, o campo terá de ser revisto para NIF, armazenado como texto e com validação baseada em regras angolanas confirmadas. `CEP` e os campos de endereço refletem nomenclatura brasileira e necessitam de adaptação para província, município, bairro e referências locais. Não se deve inventar uma regra de validação do NIF.

O `DbInitializer` insere clientes e contactos demonstrativos com dados brasileiros. Estes registos devem ser separados de dados reais e não podem aparecer numa instalação comercial como se fossem clientes verdadeiros.

## 6. Composição da aplicação e lacunas funcionais

O `HomeController` só expõe Index, About, Contact e Error. A página inicial contém o carrossel e o conteúdo demonstrativo do template ASP.NET. O layout conserva a navegação Home/About/Contact, marca técnica `SCG.UI.Web` e rodapé datado de 2018.

Na configuração de serviços observada, os DbContexts estão registados, mas não foi encontrada a composição explícita de `IClienteService`/`IContatoService` com as respetivas implementações e repositórios. Não foram encontrados controllers de gestão de clientes/contactos na árvore analisada. Isto significa que o domínio existe parcialmente, mas ainda não está exposto como fluxo de CRM utilizável.

## 7. Riscos iniciais a tratar

1. Framework e dependências muito antigos.
2. Ausência de baseline de build e de testes automatizados confirmados.
3. Serviços/repositórios de domínio sem regras de negócio suficientes.
4. Ausência de fluxos MVC de clientes/contactos confirmados.
5. Identidade e dados comerciais usam contextos distintos; a estratégia de migração e integridade tem de ser planeada.
6. Configuração de base de dados aponta para LocalDB, adequado a desenvolvimento, não a uma instalação multi-PC.
7. Identificadores e campos brasileiros (CPF/CEP) não correspondem ao contexto angolano.
8. UI ainda é o template técnico, em inglês e com dependências visuais antigas.
9. É necessário rever segurança de autenticação, cookies, CSRF, HTTPS, gestão de segredos, autorização por função e logs numa auditoria dedicada.

## 8. Direção de produto aprovada para planeamento

O WebAppSGC será tratado como produto instalável de gestão comercial/CRM para Angola, com duas edições sobre um núcleo de negócio partilhado:

- **Individual:** uma instalação num computador, dados locais e funcionamento offline.
- **Empresarial:** aplicação centralizada numa rede local, vários utilizadores/computadores e base de dados no servidor da empresa.

A arquitetura final e os providers de base de dados permanecem sujeitos a prova técnica. A separação de lógica de negócio e persistência é requisito; a seleção de tecnologia não deve preceder o levantamento de compatibilidade e dados.

O âmbito inicial do produto é gestão de clientes, contactos, endereços, atividades e acompanhamento, relatórios básicos, utilizadores/permissões e cópias de segurança. Não se deve apresentar o sistema como emissor de faturas fiscais ou integração AGT sem requisitos, enquadramento e validação específicos.

## 9. Próximas tarefas obrigatórias antes de modernizar funcionalidades

- Inventariar todas as migrações EF, tabelas, chaves, índices, relações e dados de demonstração.
- Auditar todos os mapeamentos e repositórios, incluindo Dapper/NHibernate, e confirmar o que é realmente utilizado.
- Auditar Identity, autorização, cookies, recuperação de conta e configuração de produção.
- Preparar ambiente de build compatível e executar build baseline; registar erros reais sem os ocultar.
- Definir testes automatizados mínimos para domínio, persistência e autenticação.
- Criar cópia de segurança verificável antes de qualquer migração de esquema ou dados.
- Definir estratégia de atualização por etapas e critérios de rollback.
- Só então iniciar alterações estruturais e a construção dos primeiros fluxos CRM.

## 10. Registo de execução

- [x] Árvore do repositório e estrutura dos projetos inspecionadas.
- [x] Frameworks, dependências principais e configuração de persistência identificados.
- [x] Entidades, serviços, repositórios, contextos e UI inicial inspecionados.
- [x] Branch isolada criada e confirmada.
- [ ] Build baseline executado.
- [ ] Testes automatizados executados.
- [ ] Backup verificável produzido.
- [ ] Migrações e dados reais integralmente auditados.
- [ ] Auditoria de segurança concluída.
- [ ] Plano de migração de dados aprovado tecnicamente.
