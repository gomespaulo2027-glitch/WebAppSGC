#define AppName "WebAppSGC Individual"
#define AppVersion "1.0.0"
#define AppPublisher "WebAppSGC"
#define AppExe "SCG.UI.Web.exe"
[Setup]
AppId={{B6C8F6B8-7C0B-4C90-AF27-5B68D2E21C01}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\WebAppSGC
DefaultGroupName=WebAppSGC
OutputDir=..\artifacts\installer
OutputBaseFilename=WebAppSGC-Individual-Setup-x64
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
Source: "WebAppSGC-Individual.url"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{group}\WebAppSGC"; Filename: "{app}\WebAppSGC-Individual.url"
Name: "{group}\Desinstalar WebAppSGC"; Filename: "{uninstallexe}"
[Run]
Filename: "powershell.exe"; Parameters: "-NoProfile -ExecutionPolicy Bypass -File ""{app}\scripts\Install-WebAppSGC-Service.ps1"" -InstallDir ""{app}"""; Flags: runhidden waituntilterminated
[UninstallRun]
Filename: "powershell.exe"; Parameters: "-NoProfile -ExecutionPolicy Bypass -File ""{app}\scripts\Remove-WebAppSGC-Service.ps1"""; Flags: runhidden waituntilterminated
