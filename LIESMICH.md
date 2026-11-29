# Sinamics V20 Spindel-Plugin für UCCNC – Version 2.1.0

## Einbauen

1. Alle Dateien aus diesem ZIP in deinen bisherigen Projektordner kopieren (dort, wo `Plugintest.csproj` liegt) und überschreiben.
2. `Plugintest.sln` in Visual Studio öffnen, **Release | x86** wählen und erstellen.
   Die DLL landet wie bisher über den Ausgabepfad `..\..\..\` im UCCNC-Plugin-Ordner.
   Alternativ `bin\...\Plugintest.dll` von Hand nach `UCCNC\Plugins` kopieren.
3. UCCNC starten, unter *Configuration → General settings → Plugins* prüfen, dass das Plugin aktiviert ist.
   Der Anzeigename ist jetzt „Sinamics V20 Spindel (Modbus)“, der Dateiname bleibt `Plugintest.dll`.
4. Beim Start öffnet sich das Fenster mit dem Log. Über *Einstellungen...* COM-Port usw. einstellen.
   Ein geschlossenes Fenster wird nur versteckt. Wieder öffnen kannst du es mit einem Makro: `exec.Informplugin("Plugintest.dll", "show");`

Die Einstellungen werden in `SinamicsV20.cfg`, das Log in `SinamicsV20_log.txt` gespeichert, jeweils neben der DLL.

## Was neu ist

- Kommunikation in einem eigenen Thread. UCCNC wird nicht mehr durch `Thread.Sleep` ausgebremst.
- Die Antworten des V20 werden gelesen und geprüft (CRC, Ausnahmecodes). Zusätzlich werden das Zustandswort (ZSW, 40110) und die Istdrehzahl (HIW, 40111) gelesen.
- Ein Log mit Klartext-Fehlermeldungen und Lösungshinweisen.
- **Einstellungen suchen**: Probiert 9600–115200 Baud, Parität N/E/O und die Adressen 1–10 durch und meldet, womit der V20 antwortet.
- **Fehler quittieren**: Sendet Bit 7 im Steuerwort (z. B. nach F72).
- COM-Port, Baudrate, Parität, Stoppbits, Adresse und Drehzahl-Skalierung sind einstellbar (vorher fest: COM5, 9600, keine Parität, Adresse 1, 24000 U/min).
- Beim Beenden von UCCNC wird die Spindel AUS gesendet.

## Fehlersuche – Reihenfolge

1. **COM-Port**: Im Log steht „Vorhandene COM-Ports: …“. Windows vergibt nach Updates oder an einem anderen USB-Steckplatz gern eine neue Nummer. Vorher war **COM5** fest eingetragen.
2. **PuTTY schließen**: Solange PuTTY den Port offen hat, meldet das Plugin „belegt“.
3. **Einstellungen suchen** drücken (Spindel aus).
   - *Gefunden* → übernehmen, fertig.
   - *Daten kommen an, aber ungültig* → Baudrate/Parität falsch oder die Leitung ist gestört.
   - *Gar nichts* → Kabel A/B (P+ / N−) tauschen und GND verbinden. Danach die V20-Parameter unten prüfen.
4. **V20-Parameter** (falls zurückgesetzt). Am einfachsten zuerst Makro **Cn011** (Modbus RTU) laden, dann:

| Parameter | Bedeutung | Wert, den das alte Plugin brauchte |
|---|---|---|
| P0700 | Befehlsquelle | 5 (USS/Modbus RS485) |
| P1000 | Sollwertquelle | 5 (USS/Modbus RS485) |
| P2023 | RS485-Protokoll | 2 = Modbus → **danach V20 ganz aus- und einschalten** |
| P2010[0] | Baudrate | 6 = 9600 |
| P2021 | Modbus-Adresse | 1 |
| P2034 | Parität | 0 = keine (**ab Werk vermutlich 2 = gerade!**) |
| P2035 | Stoppbits | 1 |
| P2000 | Bezugsfrequenz | Frequenz deiner Spindel bei 24000 U/min (z. B. 400 Hz) |
| P2014[0] | Telegrammausfallzeit | z. B. 1000 ms, damit die Spindel bei Kabelbruch stoppt |

   Wurde der V20 zurückgesetzt, steht die Parität wahrscheinlich auf „gerade“, das alte Plugin sendete aber „keine“. Die Suche findet beides.
5. **ZSW im Fenster**: „STÖRUNG“ → Fehlernummer am V20 ablesen und quittieren. Fehlt „PZD-Führung“, stimmen P0700/P1000 nicht.

## Auf Drehzahl warten (ab 2.1.0)

`Makro\M1003.txt` nach `UCCNC\Profiles\Macro_<Profilname>\` kopieren.
Im G-Code nach `M3`/`M4` die Zeile `M1003` einfügen (der angepasste Postprozessor macht das automatisch).
M1003 fragt das Plugin alle 100 ms, ob die Istdrehzahl des V20 bis auf 5 % an der Solldrehzahl liegt.
Nach spätestens 20 s ohne Erfolg wird das Programm gestoppt.
Aus eigenen Makros geht das auch direkt: `exec.Informplugin("Plugintest.dll", "atspeed")` liefert `true` oder `false`.

## Aufruf aus Makros

`exec.Informplugin("Plugintest.dll", "ack")` quittiert einen Fehler, `"show"` zeigt das Fenster.
Der Rückgabewert ist der Verbindungsstatus als Text.
