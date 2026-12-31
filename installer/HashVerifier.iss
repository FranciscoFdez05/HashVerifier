; Inno Setup script. Compiled by scripts/build.ps1 -Publish, which passes:
;   /DAppVersion=<X.Y.Z> /DRuntime=<win-x64|win-x86|win-arm64> /DSourceDir=<publish folder> /O<output folder>

; Never change AppId: it is how Windows recognizes an upgrade of the same program.
; It can only be overridden (/DAppId=...) to test upgrades without touching a real installation.
#ifndef AppId
  #define AppId "{{6E0B6C0E-5B0B-4B0F-9C39-6E4E2B1D7A52}"
#endif

[Setup]
AppId={#AppId}
AppName=HashVerifier
AppVersion={#AppVersion}
AppVerName=HashVerifier {#AppVersion}
AppPublisher=FranciscoFdez05
AppPublisherURL=https://github.com/FranciscoFdez05
AppSupportURL=https://github.com/FranciscoFdez05/HashVerifier/issues
AppCopyright=© 2026 FranciscoFdez05
AppUpdatesURL=https://github.com/FranciscoFdez05/HashVerifier/releases
VersionInfoVersion={#AppVersion}
VersionInfoProductTextVersion={#AppVersion}
VersionInfoDescription=HashVerifier installer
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
; The app updates itself by running this installer with /SILENT /RELAUNCH=1 (AppUpdater.cs).
Filename: "{app}\HashVerifier.exe"; Flags: nowait runasoriginaluser; Check: RelaunchRequested

[Code]
function RelaunchRequested: Boolean;
begin
  Result := WizardSilent and (ExpandConstant('{param:RELAUNCH|0}') = '1');
end;
