# Creality Monitor – deutsche Fassung (inoffiziell)

**Version:** `1.6.0-de.5` = Creality Monitor 1.6.0 + deutscher Stand 5
**Gepflegt von:** R0g3rT
**Lizenz:** MIT (wie Creality Monitor und Bambu Bar)

Dies ist **keine offizielle Version von Creality**. Die Fassung ergänzt Creality Monitor um eine
deutsche Oberfläche und behebt einige Schwächen des Originals.

## Versionsschema

`<Creality-Version>-de.<Nummer>`, z. B. `1.6.0-de.5`. Die Nummer steigt bei jeder neuen Fassung.
Beides steht in `Directory.Build.props`; Programm und Installer lesen es von dort.

## Worauf die Fassung aufbaut

| Baustein | Herkunft | Lizenz |
|---|---|---|
| Creality Monitor 1.6.0 (Basis, Commit 299310e) | Creality – github.com/CrealityOfficial/creality-bar | MIT |
| Windows-Portierung | Precog29 – github.com/Precog29/bambu-bar-windows | MIT |
| Bambu Bar (macOS-Original) | rolottr / clever-mechanisms – github.com/clever-mechanisms/bambu-bar | MIT |

Weitere Bestandteile (.NET, WebView2, go2rtc, Windows Toolkit) mit ihren Lizenzen: Ordner `Licenses`.

## Änderungen gegenüber Creality Monitor 1.6.0

- Deutsche Oberfläche (`src/BambuBar/UI/Localization.German.cs`) und deutsche Texte zu 421 Druckerfehlern (`src/BambuBar.Core/Resources/creality-errors-german.json`); Sprachwahl Deutsch / English / 中文 (beim ersten Start nach Windows-Sprache)
- Schalter „Abgelaufene Creality-Zertifikate akzeptieren“ (Standard: aus). Herkunft des Zertifikats, Verwendungszweck, Identität des Druckers und die Übereinstimmung von HTTPS- und WSS-Zertifikat werden weiterhin geprüft
- Meldungen zu abgelehnten Zertifikaten nennen den Grund
- Restmenge je CFS-Fach in Prozent (Feld `percent` des Druckers)
- Abschnitt „Letzte Drucke“ auf der Druckerseite, Verlauf mit 20 statt 5 Einträgen je Drucker
- Update-Suche: im Original fest auf „Fehler“ gestellt, sucht jetzt nach neuen Versionen dieser Fassung auf GitHub
- Direkt-Update: lädt das Setup aus dem Release dieser Fassung, vergleicht Größe und SHA256 mit den Angaben von GitHub und startet es nach Rückfrage (`UpdateDownload.cs`, `UpdateFlow.cs`)
- Programmsymbol mit Eckband „MOD“ (`tools/mod/make_icon.py`), Hinweis „Inoffizielle Mod von R0g3rT · nicht von Creality“ auf der Info-Seite
- Fehler je Drucker ignorieren, Code kopieren, Meldung höchstens alle sechs Stunden (`IssueRules.cs`); eigene Seite „Benachrichtigungen“
- Seite „Aktivität“ (`ActivityLog.cs`): nur im Arbeitsspeicher, Export ohne Netzwerkadressen
- Netzwerksuche (`NetworkScan.cs`): nur auf Knopfdruck, nur private Adressen im eigenen /24-Netz, nur lesend
- Kamera auf der Druckerseite und im Tray-Fenster (`CameraView.cs`, `CameraPreview.cs`), ab Werk aus; je Drucker läuft nur ein Bild
- Hell/Dunkel/System, Transparenz der Widgets, Inhalt des Tray-Fensters, Druckbefehle ausblendbar
- Ideen dafür aus Bambu Bar 3.2.2 (MIT), eigene Umsetzung für diese Fassung
- Firmware-Version aus `DWIN sw ver`, wenn `printer sw ver` leer ist
- Beschädigte `settings.json` wird als `settings.json.damaged` gesichert statt überschrieben
- Widgets-Seite: Knöpfe zum Hinzufügen oben; Einstellungen: Drucker und Sprache vor den Farbthemen
- Datei- und Druckernamen werden nicht mehr durch die Übersetzung verändert
- Eigener Installer (`packaging/mod/installer_mod.nsi`) mit eigenem Programmordner und Registry-Schlüssel

Marken, Logos, Druckerbilder und Namen von Creality gehören Creality. Sie dienen hier nur der
Kennzeichnung der Basis dieser inoffiziellen Fassung. Bambu Lab ist eine Marke von Bambu Lab.
