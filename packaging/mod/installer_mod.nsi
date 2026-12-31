; Installer fuer die inoffizielle deutsche Fassung von Creality Monitor.
; Aufruf: makensis /DVERSION=1.6.0-de.3 /DSRCDIR=<Paketordner> /DOUTFILE=<setup.exe> installer_mod.nsi
; Eigener Name, Ordner und Registry-Schluessel: ein installierter originaler Creality Monitor bleibt unberuehrt.

Unicode True
!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "FileFunc.nsh"
!include "WinVer.nsh"
!include "x64.nsh"

!define APPNAME   "Creality Monitor Deutsch"
!define REGKEY    "Software\Microsoft\Windows\CurrentVersion\Uninstall\CrealityMonitorDE"
!define RUNKEY    "Software\Microsoft\Windows\CurrentVersion\Run"
!define REPO      "https://github.com/R0g3rT/CrealityMonitor-DE"
!ifndef VERSION
  !error "VERSION fehlt (/DVERSION=...)"
!endif
!ifndef SRCDIR
  !error "SRCDIR fehlt (/DSRCDIR=...)"
!endif
!ifndef OUTFILE
  !define OUTFILE "CrealityMonitor_${VERSION}_Setup.exe"
!endif

Name "${APPNAME} ${VERSION}"
OutFile "${OUTFILE}"
InstallDir "$PROGRAMFILES64\${APPNAME}"
InstallDirRegKey HKLM "${REGKEY}" "InstallLocation"
RequestExecutionLevel admin
SetCompressor /SOLID lzma

!ifndef ICON
  !define ICON "${__FILEDIR__}\..\..\src\BambuBar\Resources\CrealityMonitor.ico"
!endif
!define MUI_ICON   "${ICON}"
!define MUI_UNICON "${ICON}"
!define MUI_WELCOMEPAGE_TITLE "${APPNAME} ${VERSION}"
!define MUI_WELCOMEPAGE_TEXT "Inoffizielle deutsche Fassung von Creality Monitor.$\r$\n$\r$\nKeine offizielle Version von Creality. Gepflegt von R0g3rT, Lizenz MIT.$\r$\n$\r$\nEin installierter originaler Creality Monitor bleibt erhalten. Beide nutzen dieselben Drucker und Einstellungen, es kann aber immer nur einer laufen."
; /UPDATE (vom Programm gestartet): nur die Fortschrittsseite, danach startet die neue Version.
Var UpdateMode

; Nicht mit Administratorrechten starten: Explorer oeffnet das Programm als angemeldeter Benutzer.
!define MUI_FINISHPAGE_RUN
!define MUI_FINISHPAGE_RUN_FUNCTION StartApp

!define MUI_PAGE_CUSTOMFUNCTION_PRE SkipOnUpdate
!insertmacro MUI_PAGE_WELCOME
!define MUI_PAGE_CUSTOMFUNCTION_PRE SkipOnUpdate
!insertmacro MUI_PAGE_LICENSE "${SRCDIR}\LICENSE.txt"
!define MUI_PAGE_CUSTOMFUNCTION_PRE SkipOnUpdate
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_PAGE_CUSTOMFUNCTION_PRE SkipOnUpdate
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "German"
!insertmacro MUI_LANGUAGE "English"

Function StartApp
  Exec '"$WINDIR\explorer.exe" "$INSTDIR\CrealityMonitor.exe"'
FunctionEnd

Function SkipOnUpdate
  ${If} $UpdateMode = 1
    Abort
  ${EndIf}
FunctionEnd

Function .onInstSuccess
  ${If} $UpdateMode = 1
    Call StartApp
  ${EndIf}
FunctionEnd

Function .onInit
  StrCpy $UpdateMode 0
  ${GetParameters} $R0
  ClearErrors
  ${GetOptions} $R0 "/UPDATE" $R1
  ${IfNot} ${Errors}
    StrCpy $UpdateMode 1
  ${EndIf}
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "Creality Monitor braucht ein 64-Bit-Windows." /SD IDOK
    Abort
  ${EndIf}
  ${IfNot} ${AtLeastWin10}
    MessageBox MB_ICONSTOP "Creality Monitor braucht Windows 10 oder neuer." /SD IDOK
    Abort
  ${EndIf}
FunctionEnd

; Bittet einen laufenden Monitor (auch das Original) ueber sein Tray-Fenster, sich zu beenden.
!macro CloseMonitor
  StrCpy $1 0
  ${Do}
    FindWindow $0 "" "Creality Monitor tray"
    ${If} $0 = 0
      ${ExitDo}
    ${EndIf}
    ${If} $1 = 0
      DetailPrint "Laufender Creality Monitor wird beendet..."
    ${EndIf}
    ${If} $1 >= 20
      MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Creality Monitor laeuft noch. Bitte im Infobereich per Rechtsklick beenden und dann auf Wiederholen klicken." /SD IDCANCEL IDRETRY +2
      Abort "Abgebrochen: Creality Monitor laeuft noch."
      StrCpy $1 0
    ${EndIf}
    System::Call 'user32::PostMessage(p r0, i 0x0010, p 0, p 0)'
    Sleep 500
    IntOp $1 $1 + 1
  ${Loop}
  Sleep 500
!macroend

Section "Install"
  !insertmacro CloseMonitor
  SetShellVarContext all
  SetOutPath "$INSTDIR"
  File /r "${SRCDIR}\*.*"
  WriteUninstaller "$INSTDIR\Uninstall.exe"

  CreateDirectory "$SMPROGRAMS\${APPNAME}"
  CreateShortCut "$SMPROGRAMS\${APPNAME}\${APPNAME}.lnk" "$INSTDIR\CrealityMonitor.exe"
  CreateShortCut "$SMPROGRAMS\${APPNAME}\Deinstallieren.lnk" "$INSTDIR\Uninstall.exe"
  CreateShortCut "$DESKTOP\${APPNAME}.lnk" "$INSTDIR\CrealityMonitor.exe"

  WriteRegStr   HKLM "${REGKEY}" "DisplayName"     "${APPNAME}"
  WriteRegStr   HKLM "${REGKEY}" "DisplayVersion"  "${VERSION}"
  WriteRegStr   HKLM "${REGKEY}" "Publisher"       "R0g3rT (inoffizielle Fassung von Creality Monitor)"
  WriteRegStr   HKLM "${REGKEY}" "DisplayIcon"     "$INSTDIR\CrealityMonitor.exe"
  WriteRegStr   HKLM "${REGKEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr   HKLM "${REGKEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr   HKLM "${REGKEY}" "URLInfoAbout"    "${REPO}"
  WriteRegDWORD HKLM "${REGKEY}" "NoModify" 1
  WriteRegDWORD HKLM "${REGKEY}" "NoRepair" 1
SectionEnd

Section "Uninstall"
  !insertmacro CloseMonitor
  SetShellVarContext all
  Delete "$DESKTOP\${APPNAME}.lnk"
  RMDir /r "$SMPROGRAMS\${APPNAME}"
  ; Nur die eigenen Dateien, falls ein anderer Ordner gewaehlt wurde.
  Delete "$INSTDIR\CrealityMonitor.exe"
  Delete "$INSTDIR\Creality-Monitor-icon.png"
  Delete "$INSTDIR\LICENSE.txt"
  Delete "$INSTDIR\MOD_NOTICE.md"
  RMDir /r "$INSTDIR\Licenses"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  ; Autostart nur entfernen, wenn er auf diese Installation zeigt.
  ReadRegStr $0 HKCU "${RUNKEY}" "Creality Monitor"
  ${If} $0 == '"$INSTDIR\CrealityMonitor.exe" --background'
    DeleteRegValue HKCU "${RUNKEY}" "Creality Monitor"
  ${EndIf}
  DeleteRegKey HKLM "${REGKEY}"
  ; Drucker und Einstellungen (%APPDATA%\Creality Monitor) bleiben erhalten
SectionEnd
