
; LabCalculation Windows Installer

!include "MUI2.nsh"

Name "LabCalculation"
OutFile "LabCalculation-Setup.exe"

InstallDir "$PROGRAMFILES64\LabCalculation"
RequestExecutionLevel admin

Icon "Assets\LabCalculation.ico"
UninstallIcon "Assets\LabCalculation.ico"

!define APPNAME "LabCalculation"
!define VERSION "1.0.1"

; Installer pages
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES

; Uninstaller page
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "English"

Section "Install LabCalculation"

    SetShellVarContext all

    SetOutPath "$INSTDIR"

    ; Copy all published application files
    File /r "publish\win-x64\*.*"

    ; Start Menu shortcut
    CreateDirectory "$SMPROGRAMS\LabCalculation"
    CreateShortcut "$SMPROGRAMS\LabCalculation\LabCalculation.lnk" "$INSTDIR\LabCalculation.exe"

    ; Desktop shortcut
    CreateShortcut "$DESKTOP\LabCalculation.lnk" "$INSTDIR\LabCalculation.exe"

    ; Uninstaller
    WriteUninstaller "$INSTDIR\Uninstall.exe"

    ; Windows installed-app information
    WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\LabCalculation" "DisplayName" "LabCalculation"
    WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\LabCalculation" "DisplayVersion" "${VERSION}"
    WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\LabCalculation" "UninstallString" "$INSTDIR\Uninstall.exe"

SectionEnd

Section "Uninstall"

    SetShellVarContext all

    Delete "$DESKTOP\LabCalculation.lnk"
    Delete "$SMPROGRAMS\LabCalculation\LabCalculation.lnk"
    RMDir "$SMPROGRAMS\LabCalculation"

    DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\LabCalculation"

    RMDir /r "$INSTDIR"

SectionEnd
