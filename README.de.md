# Creality Monitor – deutsche Fassung

**Inoffizielle deutsche Fassung von Creality Monitor 1.6.0 mit einigen Verbesserungen.**
Druckfortschritt, Temperaturen, Filament und Kamera deiner Creality-Drucker im Infobereich und auf dem Desktop
von Windows – direkt über das eigene Netzwerk, ohne Cloud-Konto.

> **Keine offizielle Version von Creality** und nicht mit Creality verbunden. Gepflegt von [R0g3rT](https://github.com/R0g3rT). Lizenz: MIT.
>
> 🇬🇧 **English version:** [README.md](README.md)

**Aktuelle Version:** `1.6.0-de.5` (Creality Monitor 1.6.0 + deutscher Stand 5) · Windows x64

---

## Was ist anders als im Original?

| Bereich | Änderung |
|---|---|
| Sprache | Komplett deutsche Oberfläche samt 421 Fehlermeldungen des Druckers. Englisch und Chinesisch bleiben wählbar |
| Verbindung | Drucker mit abgelaufenem Creality-Zertifikat lassen sich nach eigener Zustimmung verbinden (siehe unten) |
| Filament | Restmenge je CFS-Fach in Prozent, wie vom Drucker gemeldet |
| Verlauf | Abschnitt „Letzte Drucke“ mit Ergebnis, Dauer und Zeitpunkt |
| Updates | Installierte Fassungen laden ein Update direkt in der App, prüfen die SHA256-Prüfsumme und starten es nach Rückfrage; die portable Fassung öffnet die Download-Seite |
| Fehler | Fehlermeldungen je Drucker ignorieren und Code kopieren; derselbe Fehler meldet sich höchstens alle sechs Stunden |
| Kamera | Livebild auf der Druckerseite und im Tray-Fenster (ab Werk aus), `Strg+K` öffnet das Fenster |
| Aktivität | Verbindungen, Drucke, Fehler und Befehle mit Filter und Export |
| Einrichtung | Das eigene Netzwerk nach Creality-Druckern durchsuchen |
| Darstellung | Hell, dunkel oder wie Windows; Widgets mit Transparenz; Inhalt des Tray-Fensters wählbar; Pause und Stopp ausblendbar |
| Bedienung | Widgets lassen sich ohne Scrollen hinzufügen, Drucker und Sprache stehen in den Einstellungen oben |

Vollständige Liste, Herkunft und Lizenzen: **[MOD_NOTICE.md](MOD_NOTICE.md)**

---

## Installation

1. **`CrealityMonitor_1.6.0-de.5_Setup.exe`** unter [Releases](https://github.com/R0g3rT/CrealityMonitor-DE/releases) herunterladen und ausführen.
   Alternativ die portable ZIP: irgendwohin entpacken und `CrealityMonitor.exe` starten.
2. Der Installer ist nicht digital signiert. Zeigt Windows „Der Computer wurde durch Windows geschützt“:
   **Weitere Informationen → Trotzdem ausführen**.
3. Installiert wird nach `Programme\Creality Monitor Deutsch`, mit eigenem Startmenü-Eintrag und Deinstallation.

Ein installierter originaler Creality Monitor bleibt erhalten. Beide nutzen **dieselben Drucker und Einstellungen**
(`%APPDATA%\Creality Monitor`), und es kann immer nur einer laufen. Der Installer beendet einen laufenden Monitor.

Für das Kamerabild wird die Microsoft Edge WebView2-Runtime gebraucht, die bei Windows 11 schon dabei ist.

## Drucker verbinden

Unter **Drucker hinzufügen** erscheinen die in Creality Print gespeicherten Drucker. Alternativ die IP-Adresse eingeben.

### „Das Zertifikat des Druckers konnte nicht geprüft werden“

Creality stellt die Zertifikate der Drucker nur befristet aus. Beim getesteten K2 galt es ein Jahr und lief im
August 2026 ab. Creality Monitor 1.6.0 lehnt die verschlüsselte Verbindung danach ab.

In dieser Fassung bietet die Meldung **Akzeptieren und verbinden** an. Die Einstellung ist standardmäßig aus und
gilt für alle Drucker; abschalten lässt sie sich unter **Einstellungen → Verschlüsselte Verbindung**. Auch dann wird
weiterhin geprüft, ob das Zertifikat von Creality stammt und zum gespeicherten Drucker gehört. Nicht mehr geprüft
wird nur, ob es noch gültig ist.

## Datenschutz und Sicherheit

- Der Monitor spricht im eigenen Netzwerk direkt mit dem Drucker, ohne Konto und ohne Cloud.
- Die Update-Suche fragt GitHub nur ab, wenn du sie startest oder einschaltest.
- Ältere Drucker ohne WSS verbinden sich unverschlüsselt (Ports 9999 und 7125). Das gehört nur in ein vertrauenswürdiges Netzwerk.

## Bekannte Einschränkungen

- Nur Windows x64.
- Mit echter Hardware getestet: Creality K2 mit CFS (Status, Restmengen, Vorschaubild, Kamera). Pause, Stopp und Tempo
  sind unverändert aus dem Original übernommen und hier nicht am Drucker getestet.
- Restmengen sind die Schätzung des CFS. Für die externe Spule gibt es keine.

---

## Herkunft & Dank

| Baustein | Quelle | Lizenz |
|---|---|---|
| Creality Monitor 1.6.0 (Basis) | [CrealityOfficial/creality-bar](https://github.com/CrealityOfficial/creality-bar) | MIT |
| Windows-Portierung | [Precog29/bambu-bar-windows](https://github.com/Precog29/bambu-bar-windows) | MIT |
| Bambu Bar für macOS | [clever-mechanisms/bambu-bar](https://github.com/clever-mechanisms/bambu-bar) (rolottr) | MIT |

Crealitys ursprüngliche README (chinesisch): [README.creality.md](README.creality.md).

## Selbst bauen

Branch `de-mod` = Creality-Stand `299310e` + eigene Commits. Gebraucht wird nur das .NET-SDK 10.0.404 (Windows x64):

```powershell
dotnet run --project tests/CrealityBar.Verification -c Release -- tests/CrealityBar.Verification/Fixtures
dotnet publish src/BambuBar/BambuBar.csproj -c Release -r win-x64 -o artifacts/publish
```

Installer: NSIS mit `packaging/mod/installer_mod.nsi`.

## Lizenz

MIT, siehe [LICENSE](LICENSE). Namen, Logos und Druckerbilder von Creality gehören Creality und dienen hier nur zur
Kennzeichnung der Basis dieser inoffiziellen Fassung.
