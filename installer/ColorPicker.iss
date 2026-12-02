; Installateur ColorPicker (Inno Setup 6)
; Compilé automatiquement par .github/workflows/release.yml
; En local : ISCC.exe /DAppVersion=1.3.0 /DFileVersion=1.3.0.0 installer\ColorPicker.iss

#ifndef AppVersion
  #define AppVersion "1.3.0"
#endif
#ifndef FileVersion
  #define FileVersion "1.3.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\ColorPicker\bin\Release"
#endif
#ifndef OutputDir
  #define OutputDir "..\dist"
#endif

#define AppName "ColorPicker"
#define AppExe "ColorPicker.exe"
#define AppUrl "https://github.com/nelsogi/ColorPicker"

[Setup]
; Ne jamais changer AppId : il permet aux nouvelles versions de remplacer les anciennes
AppId={{8F3C2A51-6B7D-4E2A-9C1F-3D5E7A9B1C24}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=Nelson Rossi
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}/issues
AppUpdatesURL={#AppUrl}/releases
VersionInfoVersion={#FileVersion}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
; Installation pour l'utilisateur courant, sans droits administrateur (choix possible dans l'assistant)
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
OutputDir={#OutputDir}
OutputBaseFilename={#AppName}-Setup-{#AppVersion}
SetupIconFile=..\ColorPicker\Resources\colorPickerIcon.ico
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=force

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
french.AutoStart=Lancer ColorPicker au démarrage de Windows
english.AutoStart=Start ColorPicker when Windows starts
french.OtherOptions=Autres options :
english.OtherOptions=Other options:
french.NetMissing=ColorPicker nécessite le .NET Framework 4.7.2 ou plus récent.%n%nInstallez-le depuis https://dotnet.microsoft.com/download/dotnet-framework puis relancez l'installation.
english.NetMissing=ColorPicker requires .NET Framework 4.7.2 or later.%n%nInstall it from https://dotnet.microsoft.com/download/dotnet-framework and run the setup again.

[Tasks]
Name: "startup"; Description: "{cm:AutoStart}"; GroupDescription: "{cm:OtherOptions}"
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Excludes: "*.pdb,*.xml"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "{#AppName}"; ValueData: """{app}\{#AppExe}"""; Flags: uninsdeletevalue; Tasks: startup

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
; L'application tourne dans la barre système : la fermer avant de supprimer ses fichiers
Filename: "{sys}\taskkill.exe"; Parameters: "/IM {#AppExe} /F"; Flags: runhidden; RunOnceId: "KillColorPicker"

[Code]
// .NET Framework 4.7.2 = Release 461808 (https://learn.microsoft.com/dotnet/framework/migration-guide/how-to-determine-which-versions-are-installed)
function InitializeSetup(): Boolean;
var
  Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release)
            and (Release >= 461808);
  if not Result then
    SuppressibleMsgBox(CustomMessage('NetMissing'), mbCriticalError, MB_OK, IDOK);
end;
