# WebAppSGC — publicação e distribuição Windows

## Componentes

- Publicação ASP.NET Core self-contained para win-x64.
- Serviço Windows WebAppSGC, criado por omissão como NT AUTHORITY\LocalService.
- Instaladores Inno Setup separados para edição Individual e servidor Empresarial.
- SQL Server é um pré-requisito independente; os instaladores não instalam SQL Server nem executam migrations automaticamente.

## Identidade do serviço

Na edição Individual, LocalService pode ser mantido se o SQL Server estiver na mesma máquina e receber apenas as permissões necessárias na base de dados.

Na edição Empresarial, não deixe o serviço a executar como LocalService quando o SQL Server estiver noutro computador: LocalService não fornece uma identidade de rede adequada. Antes de iniciar o serviço, abra services.msc, entre nas propriedades do serviço WebAppSGC e configure o separador Log On com uma conta de serviço de domínio ou gMSA aprovada. Conceda a essa identidade apenas leitura/execução na pasta da aplicação, leitura da chave privada do certificado e as permissões SQL estritamente necessárias. Não guarde a palavra-passe da conta em scripts ou appsettings.

## Gerar publicação e instaladores

Num Windows de compilação com .NET 10 SDK e Inno Setup 6:

    dotnet restore SGC.sln
    dotnet build SGC.sln --configuration Release
    dotnet test tests/SGC.ApplicationCore.Tests/SGC.ApplicationCore.Tests.csproj --configuration Release
    ./eng/Test-DeploymentScripts.ps1
    ./eng/Publish-Windows.ps1
    & "$env:ProgramFiles(x86)\Inno Setup 6\ISCC.exe" installer/WebAppSGC-Individual.iss
    & "$env:ProgramFiles(x86)\Inno Setup 6\ISCC.exe" installer/WebAppSGC-Empresarial.iss

Os ficheiros são produzidos em artifacts/installer. O workflow Windows distribution validation executa estes passos, testa o ciclo de vida do serviço e publica os instaladores como artefactos do GitHub Actions.

## HTTPS e configuração

O instalador cria o serviço, mas não o inicia automaticamente: primeiro configure SQL Server, certificado HTTPS, permissões da chave privada e variáveis de ambiente. A cadeia de ligação deve ser fornecida externamente como ConnectionStrings__DefaultConnection.

Para a edição Empresarial, configure Kestrel com HTTPS, certificado no store LocalMachine\My e porta privada aprovada. Restrinja a firewall à sub-rede da empresa. Para a edição Individual, faça bind apenas a loopback e utilize certificado confiável para o nome local. Não abra a porta na firewall. Ver SECURE-BOOTSTRAP-AND-ROLES.md para configuração do certificado.

## Backup e teste de restauro

O script scripts/Backup-Restore-SqlServer.ps1 requer o módulo PowerShell SqlServer e permissões SQL para BACKUP, RESTORE e DBCC CHECKDB. O caminho indicado em BackupFile tem de ser absoluto e acessível pela conta de serviço do motor SQL Server; o script não cria pastas no computador cliente.

Criar backup com checksum:

    ./scripts/Backup-Restore-SqlServer.ps1 -Mode Backup -Instance ".\SQLEXPRESS" -Database "BdSGC" -BackupFile "D:\SQLBackups\BdSGC.bak"

Verificar o backup, restaurá-lo para uma base temporária separada, executar DBCC CHECKDB e remover a base de verificação:

    ./scripts/Backup-Restore-SqlServer.ps1 -Mode VerifyRestore -Instance ".\SQLEXPRESS" -Database "BdSGC" -BackupFile "D:\SQLBackups\BdSGC.bak" -VerifyDatabase "BdSGC_RestoreVerification"

O script usa autenticação integrada por omissão. Para testes automatizados pode receber uma PSCredential em memória; não passe palavras-passe em argumentos de linha de comandos nem as grave em ficheiros. O teste de CI executa o wrapper SMO contra uma instância SQL Server isolada.

## Actualizações e desinstalação

1. Parar o serviço.
2. Fazer backup e executar VerifyRestore.
3. Aplicar apenas migrations aprovadas, em janela de manutenção.
4. Instalar a nova publicação e iniciar o serviço.
5. Executar smoke tests e confirmar logs.
6. Em caso de falha, repor a versão anterior e restaurar a cópia verificada.

A desinstalação remove o serviço e os binários, mas não apaga a base de dados, os backups ou a configuração externa.

## Limites de validação

A compilação dos instaladores, o ciclo de vida do serviço, a análise sintáctica dos scripts PowerShell e o processo de backup/restauro são validados em CI. Antes de distribuição comercial, ainda é necessário ensaiar uma instalação completa numa máquina Windows limpa, com certificado real, SQL Server configurado, conta de serviço definitiva, firewall, actualização e desinstalação. Windows 10 está fora do suporte geral desde 14/10/2025; a compilação não constitui garantia de suporte de segurança do sistema operativo.
