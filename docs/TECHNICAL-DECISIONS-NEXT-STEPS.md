# WebAppSGC — decisão técnica e sequência de execução

**Estado:** decisão de engenharia para a modernização; não representa funcionalidades já implementadas.  
**Branch de trabalho:** `modernization/phase-1-crm-core`  
**Regra de segurança do repositório:** manter `master` intacta até revisão, testes e aprovação explícita de integração.

## 1. Decisão executiva

Modernizar o sistema existente de forma incremental, preservando o domínio e os dados úteis. Não fazer uma reescrita integral nem mudar simultaneamente o framework, o fornecedor da base de dados e o modelo de negócio.

A aplicação atual compila com o SDK .NET 11.0.101, mas os projetos continuam a apontar para `netcoreapp2.0`. O CI verde comprova apenas restore e build; não comprova execução, testes funcionais, segurança ou compatibilidade de instalação.

## 2. Arquitetura-alvo do produto

O produto terá duas modalidades de instalação, partilhando o mesmo núcleo funcional:

- **Individual:** instalação num computador, utilizador/empresa isolados e operação local/offline. A base de dados é local ao computador.
- **Empresarial:** serviço central na rede privada da empresa, com vários computadores clientes, autenticação individual e acesso concorrente a uma base de dados central.

Cada instalação empresarial ou individual pertence a uma única empresa. Não implementar multi-tenant SaaS nesta fase. Nunca partilhar um ficheiro SQLite diretamente por uma pasta de rede entre vários computadores.

A escolha final do motor de base de dados para cada modalidade fica condicionada a uma prova de migração, concorrência, backup e restauro. Por agora, manter SQL Server para estabilizar o legado e evitar misturar mudanças independentes.

## 3. Sequência obrigatória — gates de qualidade

### Gate A — estabilização e segurança do legado

1. Manter o CI de compilação em cada alteração.
2. Criar testes automatizados mínimos para autenticação, autorização e operações de clientes.
3. Corrigir o bloqueio por tentativas falhadas de login, verificando também o estado dos utilizadores já existentes.
4. Substituir o registo público por onboarding controlado: criação do primeiro administrador na instalação e gestão posterior de utilizadores por administrador.
5. Não fechar o registo antes de existir o fluxo de bootstrap, para não bloquear instalações novas.
6. Rever autenticação externa, 2FA, recuperação de palavra-passe, cookies, CSRF, HTTPS, headers, logging e segredos.
7. Executar testes de autorização no servidor; esconder elementos na interface não é controlo de acesso.

**Gate A só fecha** quando os testes de autenticação/autorização passam e uma instalação nova consegue criar o primeiro administrador sem registo público.

### Gate B — atualização da plataforma

1. Migrar os projetos para uma versão LTS do .NET suportada na data da execução (alvo técnico atual: .NET 10 LTS).
2. Fazer a atualização em commits pequenos, preservando inicialmente SQL Server e o esquema de dados.
3. Atualizar ASP.NET Core Identity, Entity Framework Core, bibliotecas e ferramentas compatíveis.
4. Remover referências antigas e dependências vulneráveis; não suprimir avisos de segurança para obter um build verde.
5. Testar migrations existentes, arranque, login, leitura dos dados e backup/restauro.
6. Validar os requisitos reais do Windows 10 e Windows 11; não prometer compatibilidade sem ensaio no sistema operativo de destino.

**Gate B só fecha** quando build, testes, arranque e migração de uma cópia da base de dados passam.

### Gate C — modelo de dados e localização de Angola

1. Fazer inventário de tabelas, chaves, índices, relações, obrigatoriedade e dados existentes.
2. Introduzir NIF como texto, sem reutilizar o campo brasileiro CPF nem inventar regras de validação fiscal.
3. Adaptar telefone para aceitar indicativos internacionais, incluindo +244.
4. Modelar província, município, localidade, bairro e referência sem destruir endereços legados.
5. Rever contactos e email: não exigir email quando o processo comercial não o exigir.
6. Criar migrations reversíveis quando possível, com cópia de segurança e ensaio de restauro.

**Gate C só fecha** quando a migração preserva os dados e existe teste de leitura/escrita com dados angolanos fictícios.

### Gate D — funcionalidades CRM

Implementar por fatias testáveis:

1. Clientes: criar, consultar, editar, arquivar e pesquisar.
2. Contactos e múltiplos endereços por cliente.
3. Atividades, tarefas e seguimentos com datas e estados.
4. Relatórios operacionais e exportação.
5. Utilizadores, papéis e permissões por operação.
6. Configuração da empresa e preferências.
7. Backup e restauro coordenados de dados comerciais e Identity.

Não apresentar métricas que não sejam calculadas a partir de dados persistidos. Não apresentar o módulo como faturação fiscal, emissão AGT ou integração certificada sem requisitos e validação próprios.

### Gate E — distribuição

1. Definir serviço local e interface de desktop para a edição Individual.
2. Definir serviço central e clientes de rede para a edição Empresarial.
3. Implementar instalador, atualização, desinstalação, logs e recuperação.
4. Testar instalação limpa, atualização, falha de energia, backup/restauro e permissões do Windows.
5. Só publicar um instalador depois dos testes em máquinas limpas.

## 4. Estado real conhecido

| Área | Estado |
|---|---|
| Branch de modernização | Criada; separada da `master` |
| CI de restore/build | Passou em duas execuções da Fase 1 |
| Dashboard | Implementação inicial com total real de clientes |
| Lista/pesquisa/detalhe de clientes | Implementação inicial, leitura apenas |
| Testes automatizados | Ainda não demonstrados |
| Execução real da aplicação | Ainda não demonstrada |
| Framework | .NET Core 2.0, fora de suporte |
| Segurança de login | Bloqueio por falhas não ativado no código revisto |
| Registo | Público; onboarding de administrador ainda não existe |
| NIF e endereços angolanos | Não implementados |
| CRUD de clientes | Não implementado |
| Edições Individual/Empresarial | Decisão de produto; arquitetura e instaladores por implementar |

## 5. Restrições técnicas

- Não alterar `master` durante a modernização.
- Não mudar o fornecedor da base de dados no mesmo passo da atualização do framework.
- Não fazer migrations destrutivas sem backup, cópia de teste e plano de reversão.
- Não reutilizar campos brasileiros para dados angolanos.
- Não adicionar CRUD que grave dados fiscais ou pessoais sem validação server-side, autorização e testes.
- Não declarar o sistema pronto para produção com base apenas num build.
- Manter a interface simples, responsiva e orientada a tarefas; preservar a identidade visual existente até haver uma decisão de marca aprovada.

## 6. Próxima execução técnica

A próxima entrega de código deve ser um pacote isolado de **testes automatizados e preparação de migração para .NET LTS**, sem mudar o fornecedor da base de dados. Em paralelo, preparar o fluxo de bootstrap do primeiro administrador e a matriz de permissões. Só depois avançar para CRUD e migração do modelo angolano.

Esta ordem reduz o risco de construir novas funcionalidades sobre uma plataforma sem suporte e com lacunas de autenticação conhecidas.
