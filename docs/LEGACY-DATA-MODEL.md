# WebAppSGC — modelo de dados legado

**Fonte:** migrações EF Core versionadas no repositório, ambas de 2018.  
**Branch de auditoria:** `modernization/phase-0-baseline`.

## 1. Migrações encontradas

Foram encontradas duas famílias de migrações:

- Identity: `00000000000000_CreateIdentitySchema` no projeto web.
- Dados comerciais: `20180412005334_Inicio` no projeto de infraestrutura.

Não foi encontrada uma sequência posterior de migrações na árvore inspecionada. Isto descreve o repositório, não prova que uma base de dados em produção tenha exatamente este esquema.

## 2. Esquema comercial criado pela migração inicial

| Tabela | Campos/relacionamentos relevantes |
|---|---|
| Cliente | `ClienteId` (identity), `CPF varchar(11)` obrigatório, `Nome varchar(200)` obrigatório |
| Contato | `ContatoId`, `ClienteId` FK, `Email varchar(100)` obrigatório, `Nome varchar(200)` obrigatório, `Telefone varchar(15)` opcional |
| Endereco | `EnderecoId`, `ClienteId` FK, `Bairro varchar(200)` obrigatório, `CEP varchar(15)` obrigatório, `Logradouro varchar(200)` obrigatório, `Referencia varchar(400)` opcional |
| Profissao | `ProfissaoId`, `CBO varchar(10)` obrigatório, `Descricao varchar(1000)` obrigatório, `Nome varchar(400)` obrigatório |
| ProfissaoCliente | tabela de associação com FKs para Cliente e Profissao |
| Menu | `Id`, `Titulo` opcional e relação hierárquica para o próprio Menu |

Índices e regras observados:
- `Contato.ClienteId` tem índice.
- `Endereco.ClienteId` tem índice único: o modelo inicial suporta no máximo um endereço por cliente.
- `ProfissaoCliente` tem índices separados para as duas FKs.
- As FKs de Contato e ProfissaoCliente usam restrição de eliminação; Endereco foi criada com cascade para Cliente.

## 3. Esquema de autenticação

A migração Identity cria:
- `AspNetUsers`, `AspNetRoles`,
- `AspNetUserClaims`, `AspNetRoleClaims`,
- `AspNetUserLogins`, `AspNetUserRoles`,
- `AspNetUserTokens`.

O índice `UserNameIndex` é único. A estrutura inclui campos de confirmação de email/telefone, bloqueio de conta e autenticação de dois fatores.

## 4. Impactos para a edição Angola

- `CPF` é um identificador fiscal brasileiro e está limitado a 11 caracteres no esquema legado. A substituição por NIF angolano exige confirmar formato e regras oficiais, rever comprimento/índices/validação e migrar dados sem truncamento.
- `CEP`, `Logradouro` e `CBO` refletem conceitos brasileiros. A adaptação deve preservar os dados originais e introduzir campos locais com semântica correta, sem reutilizar silenciosamente os mesmos campos para significados diferentes.
- `Email` de contacto é obrigatório no esquema histórico, mas isso pode excluir clientes sem email. A regra comercial deve ser revista antes de alterar a obrigatoriedade.
- A relação de um endereço por cliente pode ser insuficiente para empresas com sede, filiais e múltiplos endereços. A cardinalidade deve ser decidida a partir do fluxo real e dos dados antes de criar uma nova migração.
- Os dados demonstrativos no `DbInitializer` usam nomes, CPFs e contactos de exemplo brasileiros. Não devem ser tratados como dados reais nem mantidos como registos de produção.

## 5. Procedimento de migração exigido

1. Obter cópia real da base de dados de origem e confirmar a versão do SQL Server e o estado de `__EFMigrationsHistory`.
2. Fazer backup nativo e testar o restauro numa instância isolada.
3. Comparar o esquema real com as duas migrações e os snapshots EF.
4. Exportar e contar registos por tabela; verificar chaves órfãs, duplicados, campos nulos e comprimentos.
5. Definir mapeamento explícito de CPF/CEP/CBO para o modelo angolano. Não converter identificadores automaticamente sem validação.
6. Migrar primeiro para uma base de ensaio, validar contagens e relações e executar testes de aceitação.
7. Manter rollback e cópia imutável da origem até aprovação final.

**Não executar migração destrutiva nem apagar/renomear colunas na base real nesta fase.**
