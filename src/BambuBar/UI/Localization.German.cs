using System.Text.RegularExpressions;

namespace BambuBar.UI;

/// <summary>German texts. In a file of their own, so changes from the original project merge without conflicts.</summary>
public static partial class L10n
{
    private static readonly Dictionary<string, string> German = new(StringComparer.Ordinal)
    {
        // Druckerzustand
        ["Idle"] = "Bereit", ["Printing"] = "Druckt", ["Printing Complete"] = "Druck fertig", ["Printing Failed"] = "Druck fehlgeschlagen",
        ["Print Abort"] = "Druck abgebrochen", ["Printing Paused"] = "Druck pausiert", ["Printing Pausing"] = "Wird pausiert",
        ["Printing Stopping"] = "Wird gestoppt", ["Printing Restoring"] = "Wird fortgesetzt", ["Preparing"] = "Vorbereitung",
        ["Offline"] = "Offline", ["In progress"] = "Läuft", ["Ended"] = "Beendet", ["Connected"] = "Verbunden", ["Not connected"] = "Nicht verbunden",
        ["Connecting"] = "Verbindet", ["Connecting…"] = "Verbindung wird aufgebaut…", ["Unknown"] = "Unbekannt",

        // Seiten und Navigation
        ["Overview"] = "Übersicht", ["All Printers"] = "Alle Drucker", ["Printer"] = "Drucker", ["Printers"] = "Drucker", ["Filament"] = "Filament",
        ["Widgets"] = "Widgets", ["Settings"] = "Einstellungen", ["About"] = "Über", ["Camera"] = "Kamera", ["Name"] = "Name", ["Model"] = "Modell",
        ["Status"] = "Status", ["Open"] = "Offen", ["Closed"] = "Geschlossen", ["Close"] = "Schließen", ["Minimize"] = "Minimieren",
        ["Maximize"] = "Maximieren", ["Restore"] = "Verkleinern", ["On"] = "Ein", ["Off"] = "Aus", ["Cancel"] = "Abbrechen", ["Save"] = "Speichern",
        ["Revert"] = "Zurücksetzen", ["Refresh"] = "Aktualisieren", ["Later"] = "Später", ["Quit"] = "Beenden", ["Try Again"] = "Erneut versuchen",
        ["Settings…"] = "Einstellungen…", ["Widgets…"] = "Widgets…", ["Selected"] = "Ausgewählt", ["Show"] = "Anzeigen", ["Showing"] = "Angezeigt",

        // Kamera
        ["Camera unavailable"] = "Kamera nicht verfügbar", ["Live camera"] = "Livebild", ["View camera"] = "Kamera anzeigen",
        ["Camera paused while minimized"] = "Kamera pausiert, solange das Fenster minimiert ist",
        ["Camera pauses when minimized and disconnects when closed."] = "Beim Minimieren pausiert die Kamera, beim Schließen wird sie getrennt.",
        ["Unpin window"] = "Nicht mehr im Vordergrund", ["Keep on top"] = "Im Vordergrund halten", ["Pinned above other windows"] = "Bleibt im Vordergrund",
        ["Reconnecting camera…"] = "Kamera wird neu verbunden…", ["Reconnect camera"] = "Kamera neu verbinden",
        ["Camera connects only while this window is open."] = "Die Kamera ist nur verbunden, solange dieses Fenster geöffnet ist.",
        ["Camera component unavailable"] = "Kamera-Komponente fehlt",
        ["Install Microsoft Edge WebView2 Runtime, then reopen the camera."] = "Bitte die Microsoft Edge WebView2-Runtime installieren und die Kamera erneut öffnen.",
        ["Get WebView2 Runtime"] = "WebView2-Runtime herunterladen",
        ["Loading preview…"] = "Vorschau lädt…", ["No task preview"] = "Keine Vorschau",
        ["The print file has no available thumbnail."] = "Die Druckdatei enthält kein Vorschaubild.", ["Current print preview"] = "Vorschau des aktuellen Drucks",
        ["Live View"] = "Kamera",

        // Farbthemen
        ["Color themes"] = "Farbthemen", ["Saved automatically"] = "Wird automatisch gespeichert", ["Preview palette"] = "Farbvorschau",
        ["Choose a palette. The window, tray and widgets update immediately."] = "Farbpalette wählen. Fenster, Infobereich und Widgets ändern sich sofort.",
        ["Desktop widgets keep a dark background. Accent colors follow your theme."] = "Desktop-Widgets behalten ihren dunklen Hintergrund. Die Akzentfarbe folgt dem Farbthema.",
        ["Solar Atelier"] = "Sonnenatelier", ["Paper & Matcha"] = "Papier & Matcha", ["Blue Hour"] = "Blaue Stunde", ["Carbon Signal"] = "Karbon & Signalrot",
        ["Botanical Pop"] = "Botanik", ["Midnight Violet"] = "Mitternachtsviolett", ["Sunset Studio"] = "Abendrot",
        ["Confident cobalt, a sunlit highlight and vermilion details."] = "Kräftiges Kobaltblau, sonniges Gelb und Details in Zinnoberrot.",
        ["Warm paper, editorial black and a fresh matcha accent."] = "Warmes Papier, tiefes Schwarz und frisches Matcha-Grün.",
        ["Quiet blue, crisp white and precise orange highlights."] = "Ruhiges Blau, klares Weiß und gezielte orange Akzente.",
        ["Cool paper, carbon typography and a clear red accent."] = "Kühles Papier, dunkle Schrift und ein klarer roter Akzent.",
        ["Fresh green with restrained lemon and pink highlights."] = "Frisches Grün mit dezentem Zitronengelb und Rosa.",
        ["A deep black canvas, silver typography and electric violet."] = "Tiefes Schwarz, silberne Schrift und leuchtendes Violett.",
        ["Warm orange, lilac structure and soft blossom surfaces."] = "Warmes Orange, Flieder und zarte Blütentöne.",

        // Drucker einrichten
        ["Welcome to Creality Monitor"] = "Willkommen bei Creality Monitor", ["Add a Creality printer"] = "Creality-Drucker hinzufügen",
        ["Print status, filament and desktop widgets — connected to Creality Print compatible printers."] = "Druckstatus, Filament und Desktop-Widgets für alle Drucker, die mit Creality Print funktionieren.",
        ["Choose a printer"] = "Drucker auswählen", ["Connection"] = "Verbindung", ["Refresh list"] = "Liste aktualisieren",
        ["1  Choose a printer"] = "1  Drucker auswählen", ["2  Connection"] = "2  Verbindung",
        ["Import Creality settings…"] = "Creality-Einstellungen importieren…", ["Add Printer…"] = "Drucker hinzufügen…",
        ["Add all saved printers"] = "Alle gespeicherten Drucker hinzufügen", ["Printer IP"] = "IP-Adresse", ["Display name"] = "Anzeigename",
        ["API key (optional)"] = "API-Schlüssel (optional)", ["Connect"] = "Verbinden", ["Reconnect"] = "Neu verbinden", ["Change…"] = "Ändern…",
        ["Forget Printer…"] = "Drucker entfernen…", ["Open Creality Print"] = "Creality Print öffnen", ["No printer set up yet."] = "Noch kein Drucker eingerichtet.",
        ["No cloud account is required."] = "Ein Cloud-Konto ist nicht nötig.", ["Checking the printer…"] = "Drucker wird geprüft…",
        ["Enter a printer IP to connect"] = "Bitte die IP-Adresse des Druckers eingeben",
        ["Enter the printer IP on the same network. Save after the connection check succeeds."] = "IP-Adresse des Druckers im selben Netzwerk eingeben. Gespeichert wird erst, wenn die Verbindungsprüfung erfolgreich war.",
        ["Enter the printer IP, or pick a device saved in Creality Print. No cloud account is required."] = "IP-Adresse eingeben oder einen in Creality Print gespeicherten Drucker auswählen. Ein Cloud-Konto ist nicht nötig.",
        ["Connected. You can add another printer here."] = "Verbunden. Hier lässt sich ein weiterer Drucker hinzufügen.",
        ["Advanced connection details"] = "Weitere Informationen zur Verbindung",
        ["Enter an IP for automatic detection. WSS uses HTTPS device information and a verified certificate. Standard WS uses port 9999 and optional Moonraker on port 7125."] = "Bei Eingabe einer IP-Adresse wird die Verbindungsart automatisch erkannt. WSS liest die Gerätedaten über HTTPS und prüft das Zertifikat. Das einfache WS nutzt Port 9999 und, falls vorhanden, Moonraker auf Port 7125.",
        ["Printer IP, ws://host:port or wss://IP"] = "IP-Adresse, ws://Host:Port oder wss://IP",
        ["Choose Creality Print deviceInfo.json"] = "deviceInfo.json von Creality Print auswählen",
        ["Creality device settings"] = "Creality-Geräteliste", ["JSON files"] = "JSON-Dateien",
        ["WSS · Encrypted"] = "WSS · verschlüsselt", ["Encrypted"] = "verschlüsselt",
        ["WSS verifies the printer certificate and device identity before connecting."] = "WSS prüft vor dem Verbinden das Zertifikat und die Identität des Druckers.",
        ["Some printers could not be verified. Select a printer to retry."] = "Einige Drucker konnten nicht geprüft werden. Bitte den betreffenden Drucker auswählen und erneut versuchen.",
        ["Refresh the Creality Print device list after an IP change."] = "Nach einer IP-Änderung bitte die Geräteliste in Creality Print aktualisieren.",
        ["Creality Monitor disconnects and removes the access code from Windows Credential Manager. Print history stays."] = "Creality Monitor trennt die Verbindung und löscht den Zugangscode aus der Windows-Anmeldeinformationsverwaltung. Der Druckverlauf bleibt erhalten.",
        ["Connect your printer"] = "Drucker verbinden", ["Reading Creality Print devices…"] = "Geräte aus Creality Print werden gelesen…", ["Set Up…"] = "Einrichten…",
        ["No printer"] = "Kein Drucker", ["No printer set up"] = "Kein Drucker eingerichtet", ["Set up to begin"] = "Zum Starten einrichten",
        ["Rename this printer in Creality Monitor"] = "Drucker in Creality Monitor umbenennen",
        ["Only in Creality Monitor, for the tray, window and widgets. The printer keeps its own name."] = "Gilt nur in Creality Monitor (Infobereich, Fenster und Widgets). Der Drucker behält seinen eigenen Namen.",
        ["Creality printer"] = "Creality-Drucker",

        // Verbindungsfehler
        ["Printer offline"] = "Drucker offline", ["No connection"] = "Keine Verbindung", ["Access code rejected"] = "Zugangscode abgelehnt",
        ["Certificate not trusted"] = "Zertifikat nicht vertrauenswürdig", ["Can't verify the printer"] = "Drucker kann nicht geprüft werden",
        ["Check the access code on the printer's screen (Settings → Network) and enter it again."] = "Bitte den Zugangscode am Drucker nachsehen (Einstellungen → Netzwerk) und erneut eingeben.",
        ["Cannot verify the HTTPS certificate. For a known WS-only printer, enter ws://IP:9999."] = "Das HTTPS-Zertifikat kann nicht geprüft werden. Bei einem Drucker, der sicher nur WS unterstützt, bitte ws://IP:9999 eingeben.",
        ["The printer certificate could not be verified."] = "Das Zertifikat des Druckers konnte nicht geprüft werden.",
        ["The printer identity does not match the saved device."] = "Der Drucker stimmt nicht mit dem gespeicherten Gerät überein. Bitte die IP-Adresse prüfen.",
        ["A secure printer requires WSS."] = "Dieser Drucker muss über WSS verbunden werden.",
        ["Invalid secure printer information."] = "Der Drucker hat ungültige Verbindungsdaten gesendet.",
        ["Secure printer information unavailable."] = "Die Verbindungsdaten des Druckers sind nicht abrufbar.",
        ["Enter the printer's IPv4 address for WSS."] = "Für WSS bitte die IPv4-Adresse des Druckers eingeben.",
        ["Control connection unavailable. Check the printer LAN permissions and connection settings."] = "Keine Steuerverbindung. Bitte die LAN-Freigabe am Drucker und die Verbindungseinstellungen prüfen.",
        ["The control connection is unavailable. Check the printer IP and LAN permissions."] = "Keine Steuerverbindung. Bitte die IP-Adresse und die LAN-Freigabe am Drucker prüfen.",
        ["The control connection is unavailable. Check its IP and LAN permissions."] = "Keine Steuerverbindung. Bitte die IP-Adresse und die LAN-Freigabe am Drucker prüfen.",
        ["Printer unavailable; check IP and LAN permissions."] = "Drucker nicht erreichbar. Bitte die IP-Adresse und die LAN-Freigabe prüfen.",
        ["The printer isn't reachable on the network."] = "Der Drucker ist im Netzwerk nicht erreichbar.",
        ["Creality Monitor keeps trying in the background."] = "Creality Monitor versucht es im Hintergrund weiter.",
        ["Computer sleeping"] = "Computer im Energiesparmodus", ["Printer closed connection"] = "Der Drucker hat die Verbindung geschlossen",
        ["Oversized printer report"] = "Zu große Statusmeldung vom Drucker", ["Printer status interface unavailable"] = "Statusschnittstelle des Druckers nicht verfügbar",
        ["This capability is unavailable on the current connection."] = "Diese Funktion steht über die aktuelle Verbindung nicht zur Verfügung.",
        ["No matching state received. Check the printer before retrying."] = "Der Drucker hat die Änderung nicht bestätigt. Bitte erst am Drucker nachsehen, dann erneut versuchen.",
        ["Read-only observation session"] = "Nur-Lese-Sitzung",
        ["The printer refused the command."] = "Der Drucker hat den Befehl abgelehnt.", ["The printer did not authorize this command."] = "Der Drucker hat diesen Befehl nicht zugelassen.",

        ["Encrypted connection"] = "Verschlüsselte Verbindung", ["Accept and connect"] = "Akzeptieren und verbinden",
        ["Accept expired Creality certificates"] = "Abgelaufene Creality-Zertifikate akzeptieren",
        ["Creality issued this certificate for a limited time only. If you accept it anyway, its origin and the printer's identity are still checked."] = "Creality stellt die Zertifikate der Drucker nur befristet aus. Wird ein abgelaufenes akzeptiert, prüft Creality Monitor weiterhin, ob es von Creality stammt und ob es der gespeicherte Drucker ist.",

        // Aktueller Druck
        ["Pause"] = "Pause", ["Resume"] = "Weiter", ["Stop"] = "Stopp",  // short: three buttons share the narrow tray panel
        ["Stop…"] = "Stoppen…",
        ["Pause the print"] = "Druck pausieren", ["Resume the print"] = "Druck fortsetzen", ["Stop the print"] = "Druck stoppen",
        ["Pausing…"] = "Wird pausiert…", ["Resuming…"] = "Wird fortgesetzt…", ["Stopping…"] = "Wird gestoppt…",
        ["The print can't be resumed after it's stopped."] = "Ein gestoppter Druck kann nicht fortgesetzt werden.", ["this print"] = "diesen Druck",
        ["Getting ready"] = "Wird vorbereitet", ["Untitled print"] = "Unbenannter Druck", ["Needs attention"] = "Bitte prüfen",
        ["Ready to remove"] = "Kann entnommen werden", ["Clear the plate to print again"] = "Für den nächsten Druck die Druckplatte freiräumen",
        ["Estimating…"] = "Wird berechnet…", ["Heating"] = "Aufheizen", ["Done"] = "Fertig", ["layers"] = "Schichten", ["left"] = "verbleibend",
        ["Starting soon"] = "Startet gleich", ["Waiting"] = "Wartet", ["Just now"] = "Gerade eben", ["Door open"] = "Tür offen",
        ["Send a job from Creality Print or the printer and it shows up here."] = "Sobald ein Druck in Creality Print oder am Drucker gestartet wird, erscheint er hier.",
        ["Recent prints"] = "Letzte Drucke",
        ["Heating hotend"] = "Hotend wird aufgeheizt", ["Auto bed leveling"] = "Automatische Nivellierung", ["Preheating heatbed"] = "Heizbett wird vorgeheizt",
        ["Changing filament"] = "Filamentwechsel", ["Paused: filament ran out"] = "Pausiert: Filament aufgebraucht", ["Paused by user"] = "Vom Benutzer pausiert",
        ["Filament ran out"] = "Filament aufgebraucht", ["By user"] = "Vom Benutzer pausiert",

        // Messwerte und Gerät
        ["Temperatures & cooling"] = "Temperaturen & Kühlung", ["Temperatures & airflow"] = "Temperaturen & Lüftung", ["Speed"] = "Tempo",
        ["Nozzle"] = "Düse", ["Nozzles"] = "Düsen", ["Door"] = "Tür", ["Light"] = "Licht", ["Part cooling"] = "Bauteilkühlung", ["Chamber"] = "Bauraum",
        ["Bed"] = "Heizbett", ["Fans"] = "Lüfter", ["Part"] = "Bauteil", ["Aux"] = "Zusatz", ["Hotend"] = "Hotend", ["Part fan"] = "Bauteillüfter",
        ["Network"] = "Netzwerk", ["Firmware"] = "Firmware", ["Update available"] = "Update verfügbar", ["Build volume"] = "Bauvolumen",
        ["Target"] = "Soll", ["Read only"] = "Nur Anzeige", ["No sensor"] = "Kein Sensor", ["Temperature unavailable"] = "Temperatur nicht verfügbar",
        ["Open frame"] = "Offener Rahmen", ["Enclosed"] = "Geschlossen", ["Enclosed, with temperature sensor"] = "Geschlossen, mit Temperatursensor",
        ["Four-spool rack / CFS"] = "4-fach-Spulenhalter / CFS", ["Device-reported slots"] = "Vom Drucker gemeldete Fächer",
        ["Wi-Fi excellent"] = "WLAN sehr gut", ["Wi-Fi good"] = "WLAN gut", ["Wi-Fi fair"] = "WLAN mittel", ["Wi-Fi weak"] = "WLAN schwach",
        ["Wi-Fi poor"] = "WLAN sehr schwach", ["Ethernet"] = "Ethernet",
        ["Hardened steel"] = "Gehärteter Stahl", ["Stainless steel"] = "Edelstahl", ["Tungsten carbide"] = "Wolframcarbid",
        ["Turn Chamber Light Off"] = "Bauraumlicht ausschalten", ["Turn Chamber Light On"] = "Bauraumlicht einschalten",
        ["Turn the chamber light off"] = "Bauraumlicht ausschalten", ["Turn the chamber light on"] = "Bauraumlicht einschalten",
        ["Chamber light, on"] = "Bauraumlicht, ein", ["Chamber light, off"] = "Bauraumlicht, aus",
        ["Official Creality Print model image"] = "Offizielles Modellbild aus Creality Print", ["Model image unavailable"] = "Kein Modellbild verfügbar",

        // Filament
        ["Empty"] = "Leer", ["empty"] = "leer", ["Empty slot"] = "Leeres Fach", ["Feed needed"] = "Filament laden", ["empty / feed needed"] = "leer / Filament laden",
        ["Remaining"] = "Restmenge", ["Remaining: unknown"] = "Restmenge unbekannt", ["Not measured"] = "Nicht gemessen", ["Ext"] = "Extern",
        ["Load a spool to see it here"] = "Wird angezeigt, sobald eine Spule eingelegt ist", ["External spool"] = "Externe Spule", ["Drying"] = "Trocknung",
        ["Four-spool rack"] = "4-fach-Spulenhalter", ["No material system reported"] = "Kein Materialsystem gemeldet",
        ["CFS, four-spool rack and external-holder data appear when reported by this device."] = "CFS, 4-fach-Spulenhalter und externe Spule erscheinen, sobald der Drucker sie meldet.",
        ["Device-reported CFS, four-spool rack and external holder"] = "CFS, 4-fach-Spulenhalter und externe Spule laut Drucker",
        ["Filament appears once Creality Monitor is connected."] = "Das Filament wird angezeigt, sobald Creality Monitor verbunden ist.",
        ["Set up your printer on the Printer page."] = "Den Drucker bitte auf der Seite „Drucker“ einrichten.",
        ["The external holder can’t weigh the spool."] = "Der externe Spulenhalter kann die Restmenge nicht messen.",
        ["This firmware does not provide a verified remaining percentage or spool weight."] = "Der Drucker meldet für diese Spule keine Restmenge.",
        ["Remaining amount as estimated by the CFS."] = "Restmenge laut Schätzung des CFS.",

        // Infobereich und Startverhalten
        ["Open Creality Monitor"] = "Creality Monitor öffnen", ["Quit Creality Monitor"] = "Creality Monitor beenden",
        ["Tray icon"] = "Symbol im Infobereich", ["Shown in the tray"] = "Wird im Infobereich angezeigt", ["Printer in the tray"] = "Drucker im Infobereich",
        ["Show another printer"] = "Anderen Drucker anzeigen", ["Show one printer"] = "Einen Drucker anzeigen", ["Show all printers"] = "Alle Drucker anzeigen",
        ["Automatic"] = "Automatisch", ["While printing, show"] = "Beim Drucken anzeigen", ["Icon only"] = "Nur Symbol", ["Progress"] = "Fortschritt",
        ["Time left"] = "Restzeit", ["Progress and time left"] = "Fortschritt und Restzeit",
        ["Automatic shows whichever printer is busy (paused first, then printing), otherwise the one you last looked at."] = "„Automatisch“ zeigt den aktiven Drucker (zuerst pausierte, dann druckende), sonst den zuletzt angesehenen.",
        ["The tray icon shows the printer, with the part rising inside it as it prints."] = "Das Symbol zeigt den Drucker, in dem das Bauteil mit dem Druck wächst.",
        ["The tray icon shows the percentage, with a bar of the progress under it."] = "Das Symbol zeigt den Prozentwert mit einem Fortschrittsbalken darunter.",
        ["The tray icon shows the time left in hours or minutes, with a bar of the progress under it."] = "Das Symbol zeigt die Restzeit in Stunden oder Minuten mit einem Fortschrittsbalken darunter.",
        ["The tray icon shows the printer filling as it prints; hover it for the percentage and time left."] = "Das Symbol zeigt den Drucker, der sich mit dem Druck füllt. Prozentwert und Restzeit erscheinen beim Überfahren mit der Maus.",
        ["Open at sign-in"] = "Bei der Anmeldung starten", ["Open Creality Monitor at sign-in"] = "Creality Monitor bei der Anmeldung starten",
        ["Open Startup Apps"] = "Autostart-Apps öffnen",
        ["Creality Monitor is turned off in Settings → Apps → Startup, so Windows won't start it."] = "Creality Monitor ist unter Einstellungen → Apps → Autostart ausgeschaltet. Windows startet es deshalb nicht.",
        ["At sign-in Creality Monitor starts in the notification area only, without a window. Click the tray icon, or run Creality Monitor again, to see this window. If the icon is hidden, drag it out of the overflow (^) onto the taskbar, or turn it on in Settings → Personalization → Taskbar."] = "Bei der Anmeldung startet Creality Monitor ohne Fenster im Infobereich. Dieses Fenster öffnet sich per Klick auf das Symbol oder durch erneutes Starten. Ist das Symbol ausgeblendet, lässt es sich aus dem Überlaufmenü (^) auf die Taskleiste ziehen oder unter Einstellungen → Personalisierung → Taskleiste einschalten.",
        ["Set up Creality Monitor"] = "Creality Monitor einrichten",

        // Einstellungen
        ["Language"] = "Sprache", ["Notifications"] = "Benachrichtigungen", ["Controls"] = "Steuerung",
        ["Serial number"] = "Seriennummer", ["IP address"] = "IP-Adresse", ["Updates"] = "Updates", ["Desktop widgets"] = "Desktop-Widgets",
        ["Creality Monitor watches all of them at once."] = "Creality Monitor überwacht alle gleichzeitig.",
        ["Print finished"] = "Druck fertig", ["Print started"] = "Druck gestartet", ["Print failed"] = "Druck fehlgeschlagen",
        ["Print failed, canceled or an error"] = "Druck fehlgeschlagen, abgebrochen oder Fehler", ["Print paused (filament runout, user)"] = "Druck pausiert (Filament leer oder durch Benutzer)",
        ["Notifications appear in Windows' notification center; click one to show that printer. Focus assist and Do Not Disturb can hold them back."] = "Benachrichtigungen erscheinen im Windows-Benachrichtigungscenter. Ein Klick darauf zeigt den Drucker. „Nicht stören“ und der Fokusmodus können sie zurückhalten.",
        ["Ask before stopping a print"] = "Vor dem Stoppen nachfragen",
        ["Controls use the same LAN commands as Creality Print. A command is confirmed only after matching printer telemetry arrives."] = "Die Steuerung nutzt dieselben LAN-Befehle wie Creality Print. Ein Befehl gilt erst als bestätigt, wenn der Drucker den neuen Zustand meldet.",
        ["Check for updates automatically"] = "Automatisch nach Updates suchen", ["Check Now"] = "Jetzt suchen", ["Checking…"] = "Suche läuft…",
        ["Check for Updates…"] = "Nach Updates suchen…", ["Checking for Updates…"] = "Suche nach Updates…", ["Download"] = "Herunterladen",
        ["Up to date"] = "Aktuell", ["You're up to date"] = "Alles aktuell", ["Not checked yet"] = "Noch nicht geprüft", ["Couldn’t check"] = "Prüfung nicht möglich",
        ["Couldn’t check for updates"] = "Suche nach Updates nicht möglich", ["Creality Monitor is up to date"] = "Creality Monitor ist aktuell",
        ["Couldn’t reach GitHub. Check your connection and try again."] = "GitHub ist nicht erreichbar. Bitte die Verbindung prüfen und erneut versuchen.",
        // 1.6.0-de.4
        ["Activity"] = "Aktivität",
        ["Connections, prints, faults and commands since Creality Monitor started."] = "Verbindungen, Drucke, Fehler und Befehle seit dem Start von Creality Monitor.",
        ["Export…"] = "Exportieren…",
        ["Clear"] = "Leeren",
        ["Everything"] = "Alles",
        ["Prints"] = "Drucke",
        ["Faults"] = "Fehler",
        ["Commands"] = "Befehle",
        ["Nothing recorded yet"] = "Noch nichts aufgezeichnet",
        ["Events appear here as they happen."] = "Ereignisse erscheinen hier, sobald sie eintreten.",
        ["Export the activity log"] = "Aktivitätsprotokoll exportieren",
        ["Pause sent"] = "Pause gesendet",
        ["Resume sent"] = "Fortsetzen gesendet",
        ["Stop sent"] = "Stopp gesendet",
        ["Light on sent"] = "Licht an gesendet",
        ["Light off sent"] = "Licht aus gesendet",
        ["Speed sent"] = "Tempo gesendet",
        ["Command confirmed"] = "Befehl bestätigt",
        ["Command not confirmed"] = "Befehl nicht bestätigt",
        ["Print running"] = "Druck läuft bereits",
        ["Print canceled"] = "Druck abgebrochen",
        ["Print ended"] = "Druck beendet",
        ["Print paused"] = "Druck pausiert",
        ["Print resumed"] = "Druck fortgesetzt",
        ["Fault reported"] = "Fehler gemeldet",
        ["Camera live"] = "Kamera verbunden",
        ["What Windows tells you about your prints."] = "Was Windows über deine Drucke meldet.",
        ["Announce"] = "Melden",
        ["The same fault is announced at most once in six hours, or again with the next print."] = "Derselbe Fehler wird höchstens einmal in sechs Stunden gemeldet, beim nächsten Druck wieder neu.",
        ["Ignored faults"] = "Ignorierte Fehler",
        ["None. Choose Ignore on a fault to hide it for that printer: in the window, the panel, the widgets and the notifications."] = "Keine. Mit „Ignorieren“ an einer Fehlermeldung wird sie für diesen Drucker ausgeblendet: im Fenster, im Tray-Fenster, in den Widgets und bei den Benachrichtigungen.",
        ["Show Again"] = "Wieder anzeigen",
        ["Ignore"] = "Ignorieren",
        ["Copy code"] = "Code kopieren",
        ["Code copied"] = "Code kopiert",
        ["Hides this message for this printer. Bring it back on the Notifications page."] = "Blendet diese Meldung für diesen Drucker aus. Zurückholen lässt sie sich auf der Seite „Benachrichtigungen“.",
        ["Tray panel"] = "Tray-Fenster",
        ["What the panel above the tray icon shows. The print and faults always appear. The camera streams only while the panel is open."] = "Was das Fenster über dem Tray-Symbol zeigt. Druck und Fehler erscheinen immer. Die Kamera überträgt nur, solange das Fenster offen ist.",
        ["Show pause, stop and speed"] = "Pause, Stopp und Tempo anzeigen",
        ["Appearance"] = "Darstellung",
        ["Light mode"] = "Hell",
        ["Dark mode"] = "Dunkel",
        ["System follows Windows' app mode. The color theme below supplies the accents."] = "„System“ richtet sich nach dem App-Modus von Windows. Das Farbthema darunter liefert die Akzente.",
        ["Transparency"] = "Transparenz",
        ["Background opacity"] = "Deckkraft des Hintergrunds",
        ["Applies to the widgets on your desktop right away. Text and colours stay solid."] = "Gilt sofort für die Widgets auf dem Desktop. Text und Farben bleiben deckend.",
        ["Show the camera on this page"] = "Kamera auf dieser Seite anzeigen",
        ["Hide the camera on this page"] = "Kamera auf dieser Seite ausblenden",
        ["Hide the camera in the tray panel"] = "Kamera im Tray-Fenster ausblenden",
        ["Open in a window"] = "In eigenem Fenster öffnen",
        ["Camera paused"] = "Kamera pausiert",
        ["The camera is shown in another place right now."] = "Die Kamera läuft gerade an anderer Stelle.",
        ["Search the network"] = "Netzwerk durchsuchen",
        ["The search asks the addresses in your own network for Creality printers. It takes a few seconds."] = "Die Suche fragt die Adressen im eigenen Netzwerk nach Creality-Druckern. Das dauert ein paar Sekunden.",
        ["Certificate expired"] = "Zertifikat abgelaufen",
        ["No printer answered in your network. Is it switched on and in the same network as this PC?"] = "Im Netzwerk hat kein Drucker geantwortet. Ist er eingeschaltet und im selben Netzwerk wie dieser PC?",
        ["The network search asks the addresses of your own network for Creality printers, only when you start it. The activity log stays in memory until Creality Monitor closes."] = "Die Netzwerksuche fragt die Adressen im eigenen Netzwerk nach Creality-Druckern, und zwar nur, wenn sie gestartet wird. Das Aktivitätsprotokoll bleibt im Arbeitsspeicher, bis Creality Monitor beendet wird.",
        ["Skip This Version"] = "Version überspringen", ["Update"] = "Aktualisieren", ["Install Now"] = "Jetzt installieren", ["Install update"] = "Update installieren",
        ["Download the update now?"] = "Das Update jetzt herunterladen?", ["Unofficial mod by R0g3rT · not from Creality"] = "Inoffizielle Mod von R0g3rT · nicht von Creality",
        ["The update could not be downloaded or verified."] = "Das Update konnte nicht geladen oder nicht geprüft werden.",
        ["Install it now? Creality Monitor closes and starts again afterwards. Running prints are not affected."] = "Jetzt installieren? Creality Monitor wird dafür beendet und danach neu gestartet. Laufende Drucke sind davon nicht betroffen.", ["Open the download page?"] = "Download-Seite öffnen?",
        ["Looks for new versions of this German edition on GitHub."] = "Sucht auf GitHub nach neuen Versionen dieser deutschen Fassung.",
        ["Show Widgets"] = "Widgets anzeigen",
        ["See what each widget size shows, put your printers on the desktop, and choose where they sit."] = "Größen ansehen, Drucker auf den Desktop legen und frei anordnen.",

        // Widgets
        ["Open the app"] = "App öffnen", ["Open the app to connect your printer"] = "App öffnen, um den Drucker zu verbinden",
        ["Enter the access code again in the app"] = "Zugangscode in der App erneut eingeben", ["Waiting for the printer"] = "Warten auf den Drucker",
        ["Open Creality Monitor, pick your printer and enter its access code. Progress, temperatures and filament show up here."] = "Creality Monitor öffnen und den Drucker verbinden. Dann erscheinen hier Fortschritt, Temperaturen und Filament.",
        ["Creality Monitor shows the printer here again as soon as it's back on the network."] = "Der Drucker erscheint hier wieder, sobald er im Netzwerk erreichbar ist.",
        ["Your printers on the desktop, in three sizes."] = "Die Drucker auf dem Desktop, in drei Größen.", ["Add a widget"] = "Widget hinzufügen",
        ["Click a size below. The widget appears at the top right of your main screen."] = "Unten eine Größe anklicken. Das Widget erscheint oben rechts auf dem Hauptbildschirm.",
        ["Drag it where you want it. It stays under your other windows, like a desktop widget, and comes back there next time."] = "An die gewünschte Stelle ziehen. Das Widget bleibt hinter den anderen Fenstern und erscheint beim nächsten Start wieder dort.",
        ["**Right-click** a widget to choose its printer, size, or to keep it above other windows. Add one widget per printer to watch them side by side; a widget left on **Follow the tray icon** shows the tray's printer."] = "Per **Rechtsklick** auf ein Widget lassen sich Drucker und Größe wählen oder das Widget im Vordergrund halten. Mit einem Widget je Drucker sind alle nebeneinander zu sehen. Mit **Wie Infobereich** zeigt das Widget den Drucker aus dem Infobereich.",
        ["**Right-click** a widget to change its size or keep it above other windows. Add more printers later and each widget can show a different one."] = "Per **Rechtsklick** auf ein Widget lässt sich die Größe ändern oder das Widget im Vordergrund halten. Bei mehreren Druckern kann jedes Widget einen anderen zeigen.",
        ["One widget is on your desktop."] = "Auf dem Desktop liegt 1 Widget.", ["Small"] = "Klein", ["Medium"] = "Mittel", ["Large"] = "Groß",
        ["Add Small"] = "Klein", ["Add Medium"] = "Mittel", ["Add Large"] = "Groß", ["Follow the tray icon"] = "Wie Infobereich",
        ["Keep Above Other Windows"] = "Im Vordergrund halten", ["Size"] = "Größe", ["Remove Widget"] = "Widget entfernen",
        ["Demo data · choose a size and state"] = "Beispieldaten · Größe und Zustand wählen", ["Preview"] = "Vorschau",
        ["Finish time"] = "Fertigstellung", ["Layers"] = "Schichten", ["Stage & pause reason"] = "Phase & Pausengrund", ["Temperatures"] = "Temperaturen",
        ["Material slots"] = "Filamentfächer", ["Live drawing"] = "Druckerbild", ["Errors"] = "Fehler", ["Last print"] = "Letzter Druck",
        ["The essentials at a glance: a progress ring with the percentage, time left and when it'll be done. Paused, it says why; finished, how long ago; idle, the temperatures and loaded spools."] = "Das Wichtigste auf einen Blick: Fortschrittsring mit Prozentwert, Restzeit und Fertigstellung. Bei einer Pause steht der Grund da, nach dem Druck die vergangene Zeit, im Leerlauf Temperaturen und eingelegte Spulen.",
        ["The printer as it is: the part growing in the filament's colour, the job and its progress, finish time and layers, and nozzle, bed and chamber temperatures."] = "Druckerbild, Auftrag und Fortschritt, Fertigstellung und Schichten sowie die Temperaturen von Düse, Heizbett und Bauraum.",
        ["Everything: progress and timing, temperature tiles, every reported spool with what's left, the newest error in plain words, and how the last print went."] = "Alles: Fortschritt und Zeiten, Temperaturen, alle gemeldeten Spulen mit Restmenge, der neueste Fehler im Klartext und das Ergebnis des letzten Drucks.",
        ["Demo: material slot 4 needs filament. Insert a spool to continue."] = "Beispiel: In Fach 4 fehlt Filament. Zum Fortsetzen eine Spule einlegen.",
        ["AMS A slot 4 filament has run out. Please insert a new filament."] = "Beispiel: Das Filament in Fach 4 ist aufgebraucht. Bitte neues Filament einlegen.",
        ["The nozzle is clogged with filament. The print has been stopped."] = "Die Düse ist verstopft. Der Druck wurde gestoppt.",

        // Über
        ["Version"] = "Version", ["This copy"] = "Diese Installation", ["System"] = "System", ["License"] = "Lizenz", ["MIT, free and open source"] = "MIT, frei und quelloffen",
        ["For bug reports"] = "Für Fehlermeldungen", ["Copy Version Info"] = "Versionsinfo kopieren", ["Copied"] = "Kopiert", ["How it works"] = "Funktionsweise",
        ["Privacy"] = "Datenschutz", ["Links"] = "Links", ["Credits"] = "Mitwirkende", ["Original Windows project"] = "Ursprüngliches Windows-Projekt (Bambu Bar)",
        ["This German edition"] = "Diese deutsche Fassung", ["Creality's edition"] = "Original von Creality", ["The original macOS app"] = "Ursprüngliche macOS-App",
        ["Unofficial German edition by R0g3rT, based on Creality's version 1.6.0. Not a Creality release."] = "Inoffizielle deutsche Fassung von R0g3rT, auf Basis der Version 1.6.0 von Creality. Keine offizielle Version von Creality.",
        ["Your Creality printer, one click away in the notification area."] = "Der Creality-Drucker, nur einen Klick entfernt im Infobereich.",
        ["Creality Monitor uses the Creality Print LAN WebSocket protocol (9999) and optional Moonraker status (7125). Standard LAN traffic is unencrypted; use a trusted local network. With WSS, the certificate's origin and the printer's identity are always checked; an expired Creality certificate is accepted only if you allow it in the settings."] = "Creality Monitor nutzt das LAN-WebSocket-Protokoll von Creality Print (Port 9999) und, falls vorhanden, Moonraker (Port 7125). Einfacher LAN-Verkehr ist unverschlüsselt und gehört nur in ein vertrauenswürdiges Netzwerk. Bei WSS werden Herkunft des Zertifikats und Identität des Druckers immer geprüft; ein abgelaufenes Creality-Zertifikat wird nur akzeptiert, wenn du das in den Einstellungen erlaubst.",
        ["The printer streams its status about once a second. Creality Monitor shows it in the notification area, keeps a short history of your prints, and draws its desktop widgets from the same live data."] = "Der Drucker sendet seinen Status etwa einmal pro Sekunde. Creality Monitor zeigt ihn im Infobereich und in den Desktop-Widgets an und führt einen kurzen Druckverlauf.",
        ["No account, no cloud, no analytics. Creality Monitor talks to your printer on your network, and the access code is stored in Windows Credential Manager."] = "Kein Konto, keine Cloud, keine Auswertung. Creality Monitor spricht im eigenen Netzwerk direkt mit dem Drucker. Der Zugangscode liegt in der Windows-Anmeldeinformationsverwaltung.",
        ["The update check reads the public release list on GitHub, only when you ask for it or turn it on."] = "Die Update-Suche liest die öffentliche Versionsliste auf GitHub, und zwar nur auf Wunsch oder wenn sie eingeschaltet ist.",
        ["Based on Bambu Bar by rolottr and the Windows port by Precog29 (MIT). Creality adaptation retains their UI, widgets and notification design."] = "Basiert auf Bambu Bar von rolottr und der Windows-Portierung von Precog29 (MIT). Oberfläche, Widgets und Benachrichtigungen stammen von dort.",
        ["Creality mappings were verified against installed Creality Print resources and read-only SPARKX i8 telemetry. Unknown measurements are not fabricated. Control commands were validated against a local simulator, not executed on your printer."] = "Laut Creality wurden die Zuordnungen mit den Daten von Creality Print und mit einem SPARKX i8 (nur lesend) geprüft, die Steuerbefehle nur an einem Simulator. Unbekannte Messwerte bleiben unbekannt.",
        ["The inherited interactive 3D drawings are generic visual approximations, not accurate SPARKX i8 CAD."] = "Die Modellbilder stammen aus Creality Print.",
        ["Bambu Lab, Bambu Studio and P2S are trademarks of Bambu Lab. Creality Monitor is an independent local adaptation, not affiliated with or endorsed by Creality or Bambu Lab."] = "Bambu Lab, Bambu Studio und P2S sind Marken von Bambu Lab. Diese deutsche Fassung ist eine private Anpassung und steht in keiner Verbindung zu Creality oder Bambu Lab.",
        ["Icon"] = "Symbol", ["Percent"] = "Prozent", ["Left"] = "Links", ["Right"] = "Rechts", ["About this app"] = "Über diese App",
        ["Refreshing…"] = "Wird aktualisiert…", ["Ask the printer for a full status report"] = "Vollständigen Status vom Drucker abrufen",
        ["Release Notes"] = "Versionshinweise", ["Report an Issue"] = "Problem melden", ["Project on GitHub"] = "Projekt auf GitHub",
        ["Standard"] = "Standard", ["Silent"] = "Leise", ["Sport"] = "Sport", ["Ludicrous"] = "Maximal",
        ["Warning"] = "Warnung", ["Error"] = "Fehler", ["Notice"] = "Hinweis",
    };

    private const RegexOptions PatternOptions = RegexOptions.Compiled | RegexOptions.CultureInvariant;
    private const string Span = @"(?:<1m|[0-9]+m|[0-9]+h(?: [0-9]+m)?|[0-9]+d(?: [0-9]+h)?)";

    private static (Regex, Func<Match, string>) G(string pattern, Func<Match, string> text) => (new Regex(pattern, PatternOptions | RegexOptions.Singleline), text);
    private static (Regex, Func<Match, string>) G(string pattern, string text) => G(pattern, m => m.Result(text));

    /// <summary>Lines around a file or printer name. They run before the text is split, so a " · " in a name does no harm.</summary>
    private static readonly (Regex Pattern, Func<Match, string> Text)[] GermanNames =
    [
        G(@"^Last: (.+)$", "Zuletzt: $1"),
        G(@"^Stop “(.+)”[?]$", m => m.Groups[1].Value == "this print" ? "Diesen Druck stoppen?" : $"„{m.Groups[1].Value}“ stoppen?"),
        G(@"^On (.+)[.] The print can't be resumed after it's stopped[.]$", "Drucker: $1. Ein gestoppter Druck kann nicht fortgesetzt werden."),
        G(@"^Forget (.+)[?]$", "$1 entfernen?"), G(@"^Use “(.+)”$", "„$1“ verwenden"),
        G(@"^The printer calls itself “(.+)”[.] This name is only used in Creality Monitor[.]$", "Der Drucker selbst heißt „$1“. Der Name hier gilt nur in Creality Monitor."),
        G(@"^Only in Creality Monitor[.] The printer still calls itself “(.+)”; rename it on the printer[.]$", "Gilt nur in Creality Monitor. Der Drucker selbst heißt weiter „$1“ und lässt sich am Gerät umbenennen."),
        G(@"^(.+) finished(?: in (" + Span + @"))?[.] It's ready to take off the plate[.]$", m => m.Groups[2].Success
            ? $"{m.Groups[1].Value} ist nach {GermanUnits(m.Groups[2].Value)} fertig und kann entnommen werden."
            : $"{m.Groups[1].Value} ist fertig und kann entnommen werden."),
        G(@"^(.+): the printer stopped the job[.]$", "$1: Der Drucker hat den Auftrag gestoppt."),
    ];

    private static readonly (Regex Pattern, Func<Match, string> Text)[] GermanPatterns =
    [
        G(@"^· (.+)$", m => "· " + T(m.Groups[1].Value)),
        G(@"^([0-9]+)% speed$", "Tempo $1%"), G(@"^Print speed: (.+)$", "Druckgeschwindigkeit: $1"),
        G(@"^Nozzle ([0-9]+)$", "Düse $1"), G(@"^Nozzle ([0-9]+° → [0-9]+°)$", "Düse $1"), G(@"^([0-9]+) nozzles$", "$1 Düsen"),
        G(@"^Updated just now$", "Gerade aktualisiert"), G(@"^Updated ([0-9]+)s ago$", "Vor $1 s aktualisiert"),
        G(@"^Updated (.+)$", m => "Aktualisiert " + GermanUnits(m.Groups[1].Value)),
        G(@"^(" + Span + @"|[0-9]+%) left$", m => "noch " + GermanUnits(m.Groups[1].Value)),
        G(@"^(≈ .+) left$", "noch $1"),
        G(@"^Done (.+)$", m => "Fertig: " + GermanUnits(m.Groups[1].Value)),
        G(@"^Finished (.+)$", m => "Fertiggestellt " + GermanUnits(m.Groups[1].Value)), G(@"^took (.+)$", m => "Dauer " + GermanUnits(m.Groups[1].Value)),
        G(@"^(" + Span + @") ago$", m => "vor " + GermanUnits(m.Groups[1].Value)),
        G(@"^At (.+)$", "Soll $1"), G(@"^Heating to (.+)$", "Heizt auf $1"), G(@"^Cooling to (.+)$", "Kühlt auf $1"),
        G(@"^Layer ([0-9]+) of ([0-9]+)$", "Schicht $1 von $2"), G(@"^Layer ([0-9]+/[0-9]+)$", "Schicht $1"),
        G(@"^Stopped at layer ([0-9]+) of ([0-9]+)$", "Gestoppt bei Schicht $1 von $2"),
        G(@"^Part cooling, (.+)$", m => "Bauteil, " + string.Join(", ", m.Groups[1].Value.Split(", ").Select(f => f switch { "aux" => "Zusatz", "chamber" => "Bauraum", _ => f }))),
        G(@"^One, up to (.+)$", "Eine, bis $1"), G(@"^Two, up to (.+)$", "Zwei, bis $1"), G(@"^Up to (.+)$", "Bis $1"), G(@"^Heated, up to (.+)$", "Beheizt, bis $1"),
        G(@"^(Wi-Fi [a-z]+|Ethernet) \((-?[0-9]+ dBm)\)$", m => $"{T(m.Groups[1].Value)} ({m.Groups[2].Value})"),
        G(@"^(Hardened steel|Stainless steel|Tungsten carbide), (TPU )?high flow$", m => $"{T(m.Groups[1].Value)}, {m.Groups[2].Value}High Flow"),
        G(@"^([0-9]+)% RH$", "$1% r. F."), G(@"^([0-9]+)% humidity$", "$1% Luftfeuchte"), G(@"^Humidity ([0-9]+)(?: of |/)5$", "Feuchte $1/5"),
        G(@"^([0-9]+) spools? loaded$", m => m.Groups[1].Value == "1" ? "1 Spule eingelegt" : $"{m.Groups[1].Value} Spulen eingelegt"),
        G(@"^([0-9]+) loaded$", "$1 eingelegt"), G(@"^selected (.+)$", "gewählt: $1"), G(@"^(.+) of filament on hand$", "$1 Filament vorrätig"),
        G(@"^Prints at (.+)$", "Drucktemperatur $1"), G(@"^Firmware (.+)$", "Firmware $1"),
        G(@"^([0-9]+) printers$", m => m.Groups[1].Value == "1" ? "1 Drucker" : $"{m.Groups[1].Value} Drucker"),
        G(@"^Found a printer on your network[.]$", "Ein Drucker im Netzwerk gefunden."), G(@"^Found ([0-9]+) printers on your network[.]$", "$1 Drucker im Netzwerk gefunden."),
        G(@"^Add all ([0-9]+) saved printers$", "Alle $1 gespeicherten Drucker hinzufügen"), G(@"^Imported ([0-9]+) device entries[.]$", "Importierte Geräte: $1"),
        G(@"^([0-9]+) widgets are on your desktop[.]$", "Auf dem Desktop liegen $1 Widgets."),
        G(@"^Connecting to (.+)…$", "Verbindung zu $1 wird aufgebaut…"), G(@"^(.+) is offline$", "$1 ist offline"), G(@"^Use Code from (.+)$", "Code aus $1 verwenden"),
        G(@"^Version (.+) for Windows$", "Version $1 für Windows"), G(@"^Version (.+) is available$", "Version $1 ist verfügbar"),
        G(@"^Get Creality Monitor (.+)$", "Creality Monitor $1 laden"), G(@"^Opens the (.+) release on GitHub$", "Öffnet Version $1 auf GitHub"),
        G(@"^Creality Monitor (.+) is available[.] You have (.+)[.]$", "Creality Monitor $1 ist verfügbar. Installiert ist $2."),
        G(@"^Creality Monitor (.+) is available$", "Creality Monitor $1 ist verfügbar"), G(@"^Creality Monitor (.+) is the newest version[.]$", "Creality Monitor $1 ist aktuell."),
        G(@"^You have (.+)[.] The update is downloaded here and starts after a question; settings and printers stay[.]$", "Installiert ist $1. Das Update wird direkt geladen und startet nach einer Rückfrage. Drucker und Einstellungen bleiben erhalten."),
        G(@"^Searching… ([0-9]+)%$", "Suche läuft… $1 %"), G(@"^Showing the latest ([0-9]+) entries[.] The export contains all of them[.]$", "Angezeigt werden die neuesten $1 Einträge. Der Export enthält alle."),
        G(@"^Downloading… ([0-9]+)%$", "Wird geladen… $1 %"), G(@"^Creality Monitor (.+) is ready to install[.]$", "Creality Monitor $1 ist bereit zur Installation."),
        G(@"^You have (.+)[.] Download and run the new installer; settings and printers stay[.]$", "Installiert ist $1. Bitte den neuen Installer herunterladen und ausführen. Drucker und Einstellungen bleiben erhalten."),
        G(@"^last checked (.+)$", m => "zuletzt geprüft " + GermanUnits(m.Groups[1].Value)), G(@"^([0-9][^ ]*) is available$", "$1 ist verfügbar"),
        G(@"^(Windows [0-9]+) \(build ([0-9]+)\)$", "$1 (Build $2)"),
        G(@"^The printer certificate could not be verified[.] (.+)$", m => "Das Zertifikat des Druckers konnte nicht geprüft werden. " + T(m.Groups[1].Value)),
        G(@"^It was not issued by Creality \(issuer: (.*)\)[.]$", "Es wurde nicht von Creality ausgestellt (Aussteller: $1)."),
        G(@"^It is valid from (.+) to (.+)[.] Check the date on the PC and the printer[.]$", m => $"Es gilt vom {GermanDate(m.Groups[1].Value)} bis {GermanDate(m.Groups[2].Value)}."),
        G(@"^Reason: (.+)[.]$", "Grund: $1."),
        G(@"^Connection failed: (.+)$", m => "Verbindung fehlgeschlagen: " + T(m.Groups[1].Value)), G(@"^Connection failed: $", "Verbindung fehlgeschlagen: "),
        G(@"^Creality LAN connection unavailable: (.+)$", m => "Keine LAN-Verbindung zum Drucker: " + T(m.Groups[1].Value)),
        G(@"^Command not confirmed: (.+)$", m => "Befehl nicht bestätigt: " + T(m.Groups[1].Value)),
        G(@"^Could not open Creality Print: (.+)$", "Creality Print konnte nicht geöffnet werden: $1"),
        G(@"^Couldn't change the startup entry: (.+)$", "Der Autostart-Eintrag konnte nicht geändert werden: $1"),
        G(@"^Could not migrate startup setting: (.+)$", "Die Autostart-Einstellung konnte nicht übernommen werden: $1"),
        // "K2: The printer refused the command.", "T1A: empty": only the part after the name is ours.
        G(@"^([^:]+): (.+)$", m => m.Groups[1].Value + ": " + T(m.Groups[2].Value)),
    ];

    private static readonly (Regex Pattern, string Replacement)[] GermanUnitRegexes =
    [
        (new(@"\b([0-9]+) sec[.] ago", PatternOptions), "vor $1 Sek."), (new(@"\b([0-9]+) min[.] ago", PatternOptions), "vor $1 Min."),
        (new(@"\b([0-9]+) hr[.] ago", PatternOptions), "vor $1 Std."), (new(@"\b([0-9]+) days ago", PatternOptions), "vor $1 Tagen"),
        (new(@"\b([0-9]+) wk[.] ago", PatternOptions), "vor $1 Wo."), (new(@"\b([0-9]+) mo[.] ago", PatternOptions), "vor $1 Mon."),
        (new(@"\b([0-9]+) yr[.] ago", PatternOptions), "vor $1 J."),
        (new(@"^yesterday$", PatternOptions), "gestern"), (new(@"^tomorrow(?= [0-9])", PatternOptions), "morgen"),
        (new(@"^(<?[0-9]+)m$", PatternOptions), "$1 min"), (new(@"^([0-9]+)h(?: ([0-9]+)m)$", PatternOptions), "$1 h $2 min"),
        (new(@"^([0-9]+)h$", PatternOptions), "$1 h"), (new(@"^([0-9]+)d ([0-9]+)h$", PatternOptions), "$1 T $2 h"), (new(@"^([0-9]+)d$", PatternOptions), "$1 T"),
    ];

    private static string GermanDate(string iso) => DateTime.TryParseExact(iso, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var date)
        ? date.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture) : iso;

    private static string GermanUnits(string text)
    {
        foreach (var (regex, replacement) in GermanUnitRegexes) text = regex.Replace(text, replacement);
        return text;
    }

    private static string TranslateGerman(string text)
    {
        foreach (var (regex, translate) in GermanNames)
            if (regex.Match(text) is { Success: true } name) return translate(name);
        if (text.Contains('\n')) return string.Join("\n", text.Split('\n').Select(T));
        if (text.IndexOf(" · ", StringComparison.Ordinal) > 0) return string.Join(" · ", text.Split(" · ").Select(T));
        var space = text.IndexOf(' ');
        if (space > 0 && int.TryParse(text.AsSpan(0, space), out var count) && PrinterStates.ContainsKey(text[(space + 1)..]))
            return $"{count}× {T(text[(space + 1)..])}";
        if (text.StartsWith("Four-spool rack ", StringComparison.Ordinal)) return German["Four-spool rack"] + text["Four-spool rack".Length..];
        foreach (var (regex, translate) in GermanPatterns)
            if (regex.Match(text) is { Success: true } match) return translate(match);
        return GermanUnits(text);
    }
}
