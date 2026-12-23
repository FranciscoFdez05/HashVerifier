; Inno Setup script. Compiled by scripts/build.ps1 -Publish, which passes:
;   /DAppVersion=<version> /DRuntime=<win-x64|win-x86|win-arm64> /DSourceDir=<publish folder> /O<output folder>

[Setup]
; Never change AppId: it is how Windows recognizes an upgrade of the same program.
AppId={{6E0B6C0E-5B0B-4B0F-9C39-6E4E2B1D7A52}
AppName=HashVerifier
AppVersion={#AppVersion}
AppVerName=HashVerifier {#AppVersion}
AppPublisher=Francisco
AppPublisherURL=https://github.com/FranciscoFdez05/HashVerifier
AppUpdatesURL=https://github.com/FranciscoFdez05/HashVerifier/releases
VersionInfoVersion={#AppVersion}
DefaultDirName={autopf}\HashVerifier
DisableProgramGroupPage=yes
; Installs for the current user without administrator rights; the user can choose "all users".
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
MinVersion=10.0
#if Runtime == "win-x64"
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#elif Runtime == "win-arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#endif
LicenseFile=..\LICENSE
SetupIconFile=..\src\HashVerifier.App\Resources\app.ico
UninstallDisplayIcon={app}\HashVerifier.exe
OutputBaseFilename=HashVerifier-{#AppVersion}-{#Runtime}-setup
WizardStyle=modern
; The executables are already compressed.
Compression=lzma2/fast

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\HashVerifier.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceDir}\hashverifier-cli.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion
Source: "..\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\HashVerifier"; Filename: "{app}\HashVerifier.exe"
Name: "{autodesktop}\HashVerifier"; Filename: "{app}\HashVerifier.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\HashVerifier.exe"; Description: "{cm:LaunchProgram,HashVerifier}"; Flags: nowait postinstall skipifsilent
