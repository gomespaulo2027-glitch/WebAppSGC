# WebAppSGC — arquitectura das edições e distribuição

## Princípios comuns

- Uma base de código e um núcleo funcional comum; a edição é definida pela topologia de instalação, não por dois produtos divergentes.
- Cada instalação pertence a uma única empresa e utiliza uma base de dados própria. Não introduzir multi-tenancy SaaS.
- SQL Server mantém-se como provider. Nenhuma base de dados de empresa deve ser partilhada por cópia de ficheiro através da rede.
- A aplicação Web é o servidor de negócio; os clientes não acedem directamente à base de dados.
- A cadeia de ligação é fornecida pela configuração do ambiente/instalador (`ConnectionStrings__DefaultConnection` ou mecanismo protegido equivalente), nunca por credenciais versionadas.
- A aplicação não executa migrations automaticamente em cada arranque. Instalação/actualização exige backup, verificação de versão e aplicação explícita do script/migration aprovado.

## Edição Individual

**Topologia:** uma máquina Windows por empresa, aplicação e SQL Server na mesma máquina, serviço HTTP limitado ao loopback (`127.0.0.1`). Utilizador abre a aplicação pelo atalho do ambiente de trabalho; uma shell WebView2 poderá substituir o browser quando a experiência estiver estabilizada.

**Dados:** instância SQL Server Express local (ou LocalDB apenas se a validação de operação, backup e arranque confirmar que serve o cenário). Não escutar na rede. A edição deve continuar funcional sem Internet depois da instalação.

**Instalador:** `WebAppSGC-Individual-Setup-x64.exe`, publicação self-contained `win-x64`, criação de atalho, configuração da instância local e assistente de primeira execução. SQL Server é pré-requisito separado e deve ser detectado/validado; não instalar silenciosamente nem assumir que está presente.

## Edição Empresarial

**Topologia:** um computador servidor na LAN executa a aplicação e aloja a base de dados central SQL Server. As estações de trabalho acedem por browser na rede privada; não executam cópias locais da base de dados nem instâncias independentes da aplicação com dados divergentes.

**Rede:** serviço escuta apenas na interface privada configurada; firewall permite a porta escolhida apenas na LAN autorizada. HTTPS obrigatório com certificado configurado. Utilizadores autenticam-se individualmente e a autorização é validada no servidor.

**Instaladores:**

- `WebAppSGC-Empresarial-Servidor-Setup-x64.exe`: aplicação/serviço, configuração do servidor, ligação SQL Server, certificado e regras de firewall documentadas.
- `WebAppSGC-Empresarial-Cliente-Access-x64.exe` (opcional): instala apenas atalho/ficheiro de acesso e instruções; não instala SQL Server nem cria bases de dados locais.

## Base de dados e migrations

- Actualmente `ApplicationDbContext` (Identity) e `ClienteContext` usam a mesma `DefaultConnection`; são contextos separados sobre a mesma base de dados configurada.
- A história de migrations Identity e CRM deve ser mantida e testada em cópia real antes de qualquer actualização.
- A migration de CRM de 2018 contém o esquema legado brasileiro (CPF, CEP, CBO) e índice único de endereço por cliente. A localização Angola e a alteração para múltiplos endereços exigem migrations explícitas, plano de conversão e testes de dados; não alterar isso durante a simples actualização do provider.
- Não usar `EnsureCreated()` nem apagar/recriar a base de dados como atalho.
- O processo de instalação deve fazer backup antes de migrar, validar o resultado e testar restauro.

## Pipeline de entrega

1. Restore, build e testes unitários.
2. Testes de integração contra SQL Server real, incluindo aplicação das migrations históricas numa base vazia e upgrade de uma cópia da base antiga.
3. Testes HTTP/auth/autorização e revisão de segurança.
4. Publicação self-contained para `win-x64`.
5. Empacotamento Inno Setup das edições Individual e Empresarial.
6. Smoke test dos instaladores em Windows 10 22H2 e Windows 11, com instalação limpa, actualização, backup/restauro e desinstalação sem apagar dados do cliente.

## Limites de lançamento

Não produzir instalador comercial enquanto os testes SQL Server/migrations, o onboarding do primeiro administrador, a autorização por perfil, HTTPS da edição Empresarial e backup/restauro não estiverem aprovados. Windows 10 está fora do suporte geral da Microsoft; compatibilidade técnica não equivale a suporte de segurança do sistema operativo.
