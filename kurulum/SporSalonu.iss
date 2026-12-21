; Spor Salonu Yönetim Sistemi kurulum betiği (Inno Setup 7).
;
; Önce uygulamayı bu klasörün altındaki "yayim" klasörüne yayımlayın (depo kökünden):
;   dotnet publish YMH219-SporSalonu -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
;     -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true
;     -p:DebugType=none -o kurulum\yayim
; Sonra: "C:\Program Files\Inno Setup 7\ISCC.exe" kurulum\SporSalonu.iss
; Kurulum dosyası kurulum\cikti klasörüne yazılır.
;
; Kurulum kullanıcı başınadır (yönetici izni istemez): veritabanı (sporsalonu.db) exe'nin yanında
; tutulduğu için uygulama, normal kullanıcının yazabildiği %LOCALAPPDATA%\Programs altına kurulur.
; Kaldırma, programın kendi dosyalarını siler; sonradan oluşan veritabanı kullanıcı verisi olduğu için kalır.

#define UygulamaAdi "Spor Salonu Yönetim Sistemi"
#define UygulamaSurumu "1.0.0"
#define Yayinci "Güray Demiröz"
#define ExeAdi "YMH219-SporSalonu.exe"

[Setup]
AppId={{B08B0D45-157C-4AE4-A088-B1597575B670}
AppName={#UygulamaAdi}
AppVersion={#UygulamaSurumu}
AppPublisher={#Yayinci}
DefaultDirName={autopf}\Spor Salonu Yönetim Sistemi
DefaultGroupName={#UygulamaAdi}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=cikti
OutputBaseFilename=SporSalonu-Kurulum-{#UygulamaSurumu}
SetupIconFile=..\YMH219-SporSalonu\logo.ico
UninstallDisplayIcon={app}\{#ExeAdi}
UninstallDisplayName={#UygulamaAdi}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "yayim\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{cm:LaunchProgram,{#UygulamaAdi}}"; Flags: nowait postinstall skipifsilent
