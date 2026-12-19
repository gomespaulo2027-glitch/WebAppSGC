# WebAppSGC — publicação e distribuição Windows

## Componentes

- Publicação ASP.NET Core self-contained para win-x64.
- Serviço Windows WebAppSGC, executado como NT AUTHORITY\LocalService.
- Instaladores Inno Setup separados para edição Individual e servidor Empresarial.
- SQL Server é um pré-requisito independente; os instaladores não instalam SQL Server nem executam migrations automaticamente.

## Gerar publicação e instaladores

Num Windows de compilação com .NET 10 SDK e Inno Setup 6:

    dotnet restore SGC.sln
    dotnet build SGC.sln --configuration Release
    dotnet test tests/SGC.ApplicationCore.Tests/SGC.ApplicationCore.Tests.csproj --configuration Release
    ./eng/Test-DeploymentScripts.ps1
    ./eng/Publish-Windows.ps1
    & "$env:ProgramFiles(x86)\Inno Setup 6\ISCC.exe" installer/WebAppSGC-Individual.iss
    & "$env:ProgramFiles(x86)\Inno Setup 6\ISCC.exe" installer/WebAppSGC-Empresarial.iss

Os ficheiros são produzidos em artifacts/installer. O workflow Windows distribution validation executa estes passos e publica os instaladores como artefacto do GitHub Actions.

## Serviço e configuração

O instalador cria o serviço, mas não o inicia automaticamente: primeiro configure SQL Server, certificado HTTPS, permissões da chave privada e variáveis de ambiente. O serviço usa LocalService. Conceda-lhe apenas as permissões estritamente necessárias.

A cadeia de ligação deve ser fornecida externamente como ConnectionStrings__DefaultConnection. Para SQL Server local, prefira autenticação integrada com uma identidade de serviço dedicada e permissões mínimas. Nunca grave passwords em appsettings ou scripts.

Para a edição Empresarial, configure Kestrel com HTTPS, certificado no store LocalMachine\My e porta privada aprovada. Restrinja a firewall à sub-rede da empresa. Para a edição Individual, faça bind apenas a loopback. Ver SECURE-BOOTSTRAP-AND-ROLES.md para configuração do certificado.

## Backup e teste de restauro

O script scripts/Backup-Restore-SqlServer.ps1 requer o módulo PowerShell SqlServer e permissões SQL para BACKUP, RESTORE e DBCC CHECKDB. O caminho do backup tem de ser acessível pela conta de serviço do motor SQL Server.

Criar backup com checksum:

    ./scripts/Backup-Restore-SqlServer.ps1 -Mode Backup -Instance ".\SQLEXPRESS" -Database "BdSGC" -BackupFile "D:\SQLBackups\BdSGC.bak"

Verificar o backup, restaurá-lo para uma base temporária separada, executar DBCC CHECKDB e remover a base de verificação:

    ./scripts/Backup-Restore-SqlServer.ps1 -Mode VerifyRestore -Instance ".\SQLEXPRESS" -Database "BdSGC" -BackupFile "D:\SQLBackups\BdSGC.bak" -VerifyDatabase "BdSGC_RestoreVerification"

O teste não substitui o backup original e não altera a base de produção. Execute-o numa janela de manutenção e valide também a recuperação funcional da aplicação sobre a base restaurada. A política de retenção e cópias externas deve ser definida pelo cliente.

## Actualizações e desinstalação

1. Parar o serviço.
2. Fazer backup e executar VerifyRestore.
3. Aplicar apenas migrations aprovadas, em janela de manutenção.
4. Instalar a nova publicação e iniciar o serviço.
5. Executar smoke tests e confirmar logs.
6. Em caso de falha, repor a versão anterior e restaurar a cópia verificada.

A desinstalação remove o serviço e os binários, mas não apaga a base de dados, os backups ou a configuração externa.

## Limites de validação

A compilação dos instaladores e a análise sintáctica dos scripts podem ser automatizadas em Windows CI. A instalação real do serviço, ACL da chave privada, conectividade SQL Server, backup/restauro e actualização/desinstalação devem ser ensaiados numa máquina Windows limpa e numa instância SQL Server de teste antes de distribuição comercial. Windows 10 está fora do suporte geral desde 14/10/2025; a compilação não constitui garantia de suporte de segurança do sistema operativo.
