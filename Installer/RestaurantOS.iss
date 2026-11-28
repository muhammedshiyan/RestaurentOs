#define MyAppName "RestaurantOS"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "RestaurantOS"
#define MyAppExeName "RestaurantOS.exe"

[Setup]
AppId={{A4C1D4AA-CC51-4D0D-AF91-7A4B2D9C1000}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\RestaurantOS
DefaultGroupName=RestaurantOS
OutputDir=..\installer-output
OutputBaseFilename=RestaurantOS-Setup-1.0.0-x64
ArchitecturesInstallIn64BitMode=x64
ArchitecturesAllowed=x64
PrivilegesRequired=admin
WizardStyle=modern
Compression=lzma2
SolidCompression=yes

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\RestaurantOS"; Filename: "{app}\RestaurantOS.exe"
Name: "{autodesktop}\RestaurantOS"; Filename: "{app}\RestaurantOS.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"

[Run]
Filename: "{app}\RestaurantOS.exe"; Description: "Launch RestaurantOS"; Flags: postinstall nowait skipifsilent
