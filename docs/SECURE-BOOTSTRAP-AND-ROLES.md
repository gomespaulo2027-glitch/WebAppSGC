# WebAppSGC — primeiro administrador e autorização

## Funções e permissões

| Função | Permissões actuais |
|---|---|
| Administrador | Dashboard, leitura de clientes e gestão de funções |
| Comercial | Dashboard e leitura de clientes |
| Operacional | Dashboard |

A gestão de funções está em /AdminUsers e só pode ser acedida por Administradores. Cada utilizador recebe uma função funcional de cada vez. A aplicação impede a remoção da função do último Administrador. Alterações são registadas no log da aplicação.

A autorização é aplicada no servidor através de políticas e atributos MVC. Esconder links na interface não constitui controlo de acesso.

## Preparação da base de dados

1. Instale/actualize a aplicação apenas depois de um backup válido.
2. Aplique as migrations aprovadas de Identity e CRM numa cópia de teste.
3. Confirme que a base de dados está actualizada antes de iniciar o serviço com o bootstrap activo.
4. O bootstrap só cria automaticamente o primeiro administrador quando a tabela de utilizadores está vazia.

## Criar o primeiro administrador numa base de dados vazia

O bootstrap está desactivado por omissão. É activado temporariamente por configuração externa, nunca por valores guardados no repositório.

Abra PowerShell como Administrador. Leia a palavra-passe sem a imprimir no terminal:

    $email = Read-Host "Email do primeiro administrador"
    $secure = Read-Host "Palavra-passe forte" -AsSecureString
    $ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    try {
        $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)
        [Environment]::SetEnvironmentVariable("BootstrapAdmin__Email", $email, "Machine")
        [Environment]::SetEnvironmentVariable("BootstrapAdmin__Password", $password, "Machine")
        [Environment]::SetEnvironmentVariable("BootstrapAdmin__Enabled", "true", "Machine")
    }
    finally {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
        Remove-Variable password -ErrorAction SilentlyContinue
    }
    Restart-Service WebAppSGC

A rotina cria as três funções e, apenas se não existir qualquer utilizador, cria a conta indicada e atribui-lhe Administrador. A política de palavra-passe exige pelo menos 10 caracteres, maiúscula, minúscula, número e carácter especial.

## Promover uma conta existente de forma controlada

Numa actualização com contas antigas sem funções, não use uma promoção automática por ordem de registo. Defina temporariamente BootstrapAdmin__ExistingUserEmail com o endereço exacto da conta que foi validada como proprietária da instalação, além de BootstrapAdmin__Enabled=true. A rotina só promove essa conta se ela já existir; não cria nem altera a palavra-passe dessa conta.

    $email = Read-Host "Email exacto da conta existente a promover"
    [Environment]::SetEnvironmentVariable("BootstrapAdmin__ExistingUserEmail", $email, "Machine")
    [Environment]::SetEnvironmentVariable("BootstrapAdmin__Enabled", "true", "Machine")
    Restart-Service WebAppSGC

Confirme o acesso administrativo e remova imediatamente as variáveis:

    [Environment]::SetEnvironmentVariable("BootstrapAdmin__Enabled", $null, "Machine")
    [Environment]::SetEnvironmentVariable("BootstrapAdmin__Email", $null, "Machine")
    [Environment]::SetEnvironmentVariable("BootstrapAdmin__Password", $null, "Machine")
    [Environment]::SetEnvironmentVariable("BootstrapAdmin__ExistingUserEmail", $null, "Machine")

Reinicie o serviço. Não coloque palavras-passe em ficheiros de código, appsettings, argumentos de linha de comandos, repositórios ou logs. A promoção existente não altera credenciais, mas deve ser feita apenas por um operador local autorizado.

Se já existirem utilizadores, o bootstrap não promove ninguém sem a configuração explícita acima. Depois, atribua as funções em /AdminUsers. Não execute SQL manual para promover utilizadores.

## Registo público

O registo público permanece disponível apenas em Development. Em Production, GET e POST de registo devolvem 404; o menu de autenticação não publica um link de registo.

## HTTPS e cookies

Os cookies de autenticação são HttpOnly, SameSite=Lax e Secure. Em Production, configure um endpoint Kestrel HTTPS e um certificado válido no repositório de certificados do computador local. Exemplo de variáveis de ambiente (ajuste o nome DNS e a porta):

    [Environment]::SetEnvironmentVariable("Kestrel__Endpoints__Https__Url", "https://0.0.0.0:8443", "Machine")
    [Environment]::SetEnvironmentVariable("Kestrel__Endpoints__Https__Certificate__Subject", "sgc.empresa.local", "Machine")
    [Environment]::SetEnvironmentVariable("Kestrel__Endpoints__Https__Certificate__Store", "My", "Machine")
    [Environment]::SetEnvironmentVariable("Kestrel__Endpoints__Https__Certificate__Location", "LocalMachine", "Machine")
    [Environment]::SetEnvironmentVariable("Kestrel__Endpoints__Https__Certificate__AllowInvalid", "false", "Machine")

O certificado deve ter chave privada, cadeia de confiança válida e permissões de leitura da chave privada para LocalService. Configure DNS e firewall para permitir apenas a LAN autorizada. Não exponha Kestrel directamente à Internet.

Na edição Individual, limite a escuta à interface loopback e utilize certificado confiável para o nome local. Não abra a porta na firewall.

## Utilizadores existentes

As contas antigas não recebem funções automaticamente. Um Administrador deve classificá-las pela necessidade de negócio. Até essa classificação, as páginas protegidas por função permanecem inacessíveis, embora o utilizador continue a poder autenticar-se e gerir a própria conta.
