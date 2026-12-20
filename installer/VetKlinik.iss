; Kurulum dosyasını üretmek için:
;   dotnet publish VetKlinik.UI -c Release -r win-x64 --self-contained true -o yayin
;   copy VetKlinik.UI\appsettings.example.json yayin\appsettings.json   (gerçek anahtarı kopyalamayın)
;   ISCC.exe installer\VetKlinik.iss
#ifndef Kaynak
  #define Kaynak "..\yayin"
#endif

[Setup]
AppName=VetKlinik
AppVersion=1.0
DefaultDirName={localappdata}\Programs\VetKlinik
DefaultGroupName=VetKlinik
PrivilegesRequired=lowest
OutputBaseFilename=VetKlinik-Kurulum
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
DisableProgramGroupPage=yes
DisableDirPage=no

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#Kaynak}\*"; DestDir: "{app}"; Excludes: "appsettings.json,*.pdb"; Flags: recursesubdirs ignoreversion
; Kullanıcının doldurduğu ayar dosyası güncellemede ezilmez.
Source: "{#Kaynak}\appsettings.json"; DestDir: "{app}"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\VetKlinik"; Filename: "{app}\VetKlinik.UI.exe"
Name: "{userdesktop}\VetKlinik"; Filename: "{app}\VetKlinik.UI.exe"; Tasks: masaustu

[Run]
Filename: "{app}\VetKlinik.UI.exe"; Description: "{cm:LaunchProgram,VetKlinik}"; Flags: nowait postinstall skipifsilent unchecked
