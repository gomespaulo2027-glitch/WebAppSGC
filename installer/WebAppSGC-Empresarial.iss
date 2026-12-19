#define AppName "WebAppSGC Empresarial - Servidor"
#define AppVersion "1.0.0"
#define AppPublisher "WebAppSGC"
#define AppExe "SCG.UI.Web.exe"
[Setup]
AppId={{D4A65A21-7D43-4A6D-9B12-5DB7D11D02B4}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\WebAppSGC
DefaultGroupName=WebAppSGC
OutputDir=..\artifacts\installer
OutputBaseFilename=WebAppSGC-Empresarial-Servidor-Setup-x64
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
[Files]
Source: "..\artifacts\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\scripts\Install-WebAppSGC-Service.ps1"; DestDir: "{app}\scripts"; Flags: ignoreversion
Source: "..\scripts\Remove-WebAppSGC-Service.ps1"; DestDir: "{app}\scripts"; Flags: ignoreversion
Source: "..\scripts\Backup-Restore-SqlServer.ps1"; DestDir: "{app}\scripts"; Flags: ignoreversion
Source: "WebAppSGC-Empresarial.url"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{group}\WebAppSGC - Servidor"; Filename: "{app}\WebAppSGC-Empresarial.url"
Name: "{group}\Desinstalar WebAppSGC"; Filename: "{uninstallexe}"
[Run]
Filename: "powershell.exe"; Parameters: "-NoProfile -ExecutionPolicy Bypass -File ""{app}\scripts\Install-WebAppSGC-Service.ps1"" -InstallDir ""{app}"""; Flags: runhidden waituntilterminated
[UninstallRun]
Filename: "powershell.exe"; Parameters: "-NoProfile -ExecutionPolicy Bypass -File ""{app}\scripts\Remove-WebAppSGC-Service.ps1"""; Flags: runhidden waituntilterminated
