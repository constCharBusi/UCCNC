# Sinamics V20 Spindel-Plugin für UCCNC

Dieses UCCNC-Plugin steuert eine Frässpindel über einen **Siemens SINAMICS V20** Frequenzumrichter per **Modbus RTU (RS485)**.
Es setzt Drehrichtung und Drehzahl aus UCCNC (M3/M4/M5, S-Wort inkl. Override), liest den Zustand und die Istdrehzahl vom V20 zurück und zeigt alles in einem Fenster mit Log an.

Aktuelle Version: **2.1.0**

---

## Inhalt

1. [Was man braucht](#1-was-man-braucht)
2. [Verdrahtung](#2-verdrahtung)
3. [Sinamics V20 einstellen](#3-sinamics-v20-einstellen)
4. [Plugin bauen](#4-plugin-bauen)
5. [Plugin in UCCNC installieren](#5-plugin-in-uccnc-installieren)
6. [Plugin-Fenster und Einstellungen](#6-plugin-fenster-und-einstellungen)
7. [Auf Drehzahl warten (M1003)](#7-auf-drehzahl-warten-m1003)
8. [Postprozessor (Fusion 360)](#8-postprozessor-fusion-360)
9. [Fehlersuche](#9-fehlersuche)
10. [Technische Details](#10-technische-details)
11. [Dateien im Repository](#11-dateien-im-repository)

---

## 1. Was man braucht

- UCCNC (getestet mit einer Version, deren `Plugininterface.dll` für .NET Framework 4 gebaut ist)
- Siemens SINAMICS V20
- USB-RS485-Adapter
- Visual Studio (z. B. Community) mit .NET Framework 4.7.2 Targeting Pack, falls du selbst baust

## 2. Verdrahtung

| USB-RS485-Adapter | SINAMICS V20 (Klemmen RS485) |
|---|---|
| A / D+ / 485+ | P+ |
| B / D− / 485− | N− |
| GND (falls vorhanden) | 0V |

- Kurze, geschirmte, verdrillte Leitung verwenden und den Schirm einseitig erden.
- Bei längeren Leitungen einen Abschlusswiderstand (120 Ω) am Leitungsende setzen.
- Kommt keine Verbindung zustande, als Erstes **A und B tauschen**. Die Beschriftung der Adapter ist nicht einheitlich.

## 3. Sinamics V20 einstellen

Am einfachsten lädst du zuerst das Anschlussmakro **Cn011** (Modbus RTU) und prüfst bzw. setzt danach diese Parameter:

| Parameter | Bedeutung | Wert |
|---|---|---|
| P0700 | Befehlsquelle | `5` = USS/Modbus über RS485 |
| P1000 | Sollwertquelle | `5` = USS/Modbus über RS485 |
| P2023 | RS485-Protokoll | `2` = Modbus → **danach V20 komplett aus- und wieder einschalten** |
| P2010[0] | Baudrate | `6` = 9600 Baud |
| P2021 | Modbus-Adresse | `1` |
| P2034 | Parität | `0` = keine |
| P2035 | Stoppbits | `1` |
| P2000 | Bezugsfrequenz | Frequenz der Spindel bei Maximaldrehzahl, z. B. `400` Hz bei 24000 U/min |
| P2014[0] | Telegrammausfallzeit | z. B. `1000` ms → Spindel stoppt, wenn die Verbindung abreißt |

Die Werte in der Tabelle sind die Plugin-Standardwerte. Andere Werte gehen auch, sie müssen dann aber im Plugin unter *Einstellungen* genauso eingetragen werden.

> **Achtung:** Nach einem Werksreset steht die Parität im V20 sehr wahrscheinlich auf „gerade“ (`P2034 = 2`). Das Plugin findet das mit **Einstellungen suchen** selbst heraus.

## 4. Plugin bauen

1. `Plugintest.sln` in Visual Studio öffnen. Liegen `.sln` und `.csproj` im selben Ordner, alternativ direkt `Plugintest.csproj` öffnen.
2. **Verweis auf `Plugininterface.dll` prüfen**
   - Die Datei liegt im UCCNC-Installationsordner, z. B. `C:\UCCNC\Plugininterface.dll`.
   - Hat *Verweise → Plugininterface* ein gelbes Warndreieck: den Verweis entfernen, über *Verweis hinzufügen → Durchsuchen* neu hinzufügen und **Lokale Kopie = False** setzen.
3. **Zielframework:** .NET Framework 4.7.2 oder höher, nicht 2.0. Das prüfst du unter *Projekt → Eigenschaften → Anwendung*.
4. **Erstellen**: *Erstellen → Projektmappe erstellen*.
   - Nicht auf ▶ *Starten* klicken. Eine Plugin-DLL kann man nicht direkt starten, die Meldung „Klassenbibliothek kann nicht direkt gestartet werden“ ist normal.
5. Ergebnis: `bin\Debug\Plugintest.dll` (bzw. `bin\Release\…`).

## 5. Plugin in UCCNC installieren

1. **UCCNC schließen.**
2. `Plugintest.dll` nach `UCCNC\Plugins\` kopieren und die alte Version überschreiben.
3. **PuTTY und andere Terminalprogramme schließen**, sonst ist der COM-Port belegt.
4. UCCNC starten.
5. Unter *Configuration → General settings → Plugins* bei **„Sinamics V20 Spindel (Modbus)“** sowohl **Enabled** als auch **Call startup** anhaken und speichern. Danach UCCNC neu starten.
6. Beim Start öffnet sich das Fenster **„Sinamics V20 Spindel v2.1.0“** mit dem Log.

Neben der DLL legt das Plugin zwei Dateien an:

| Datei | Inhalt |
|---|---|
| `SinamicsV20.cfg` | Einstellungen (Textdatei) |
| `SinamicsV20_log.txt` | Log. Ab 2 MB wird es zu `SinamicsV20_log_alt.txt` umbenannt. |

## 6. Plugin-Fenster und Einstellungen

### Statusanzeige

| Zeile | Bedeutung |
|---|---|
| Verbindung | *Verbunden* (grün) / *Keine Antwort vom V20* / *COM-Port nicht offen* (rot) |
| Schnittstelle | Aktuelle COM-Port-Einstellungen |
| UCCNC | Zustand der CW/CCW-LEDs und die angeforderte Drehzahl inkl. Override |
| Gesendet | Steuerwort (STW) und Sollwert (HSW), die an den V20 gehen |
| V20 meldet | Zustandswort (ZSW) im Klartext und Istdrehzahl |
| Statistik | Anzahl erfolgreicher und fehlerhafter Zyklen |

### Knöpfe

| Knopf | Funktion |
|---|---|
| Einstellungen… | COM-Port, Baudrate, Parität, Stoppbits, Adresse, Skalierung usw. |
| Einstellungen suchen | Probiert 9600–115200 Baud, Parität N/E/O und die Adressen 1–10 durch. Geht nur bei ausgeschalteter Spindel. |
| Fehler quittieren | Setzt eine Störung des V20 zurück (z. B. F72) |
| Log kopieren / Log leeren | Log in die Zwischenablage kopieren bzw. leeren |
| Log-Datei öffnen | Öffnet `SinamicsV20_log.txt` im Editor |
| Alle Telegramme loggen | Schreibt jedes gesendete und empfangene Telegramm als Hex ins Log (nur zur Fehlersuche) |

Mit dem **X** wird das Fenster nur versteckt, das Plugin läuft weiter. Wieder öffnen kannst du es aus einem Makro mit:

```csharp
exec.Informplugin("Plugintest.dll", "show");
```

### Einstellungen

| Einstellung | Standard | Erklärung |
|---|---|---|
| COM-Port | COM5 | Port des USB-RS485-Adapters (siehe Geräte-Manager) |
| Baudrate | 9600 | muss zu P2010 passen |
| Parität | keine | muss zu P2034 passen |
| Stoppbits | 1 | muss zu P2035 passen |
| Slave-Adresse | 1 | muss zu P2021 passen |
| U/min bei 100 % | 24000 | Spindeldrehzahl bei der Bezugsfrequenz P2000 |
| Sendezyklus | 200 ms | Wie oft Steuerwort und Sollwert gesendet werden |
| Antwort-Timeout | 250 ms | Wie lange auf eine Antwort gewartet wird |
| Fenster beim Start anzeigen | ja | |

## 7. Auf Drehzahl warten (M1003)

Damit das Programm erst losfräst, wenn die Spindel ihre Drehzahl erreicht hat:

1. `Makro/M1003.txt` nach `UCCNC\Profiles\Macro_<dein Profilname>\` kopieren.
2. Im G-Code direkt nach dem Spindelstart aufrufen:

   ```gcode
   S18000 M3
   M1003
   ```

**Ablauf von M1003:**
- 300 ms warten, bis der neue Sollwert beim V20 angekommen ist.
- Danach alle 100 ms das Plugin fragen, ob die Drehzahl erreicht ist.
- „Erreicht“ heißt: V20 läuft, keine Störung, Istdrehzahl höchstens **5 %** von der Solldrehzahl entfernt (mindestens ±1 % der Maximaldrehzahl).
- Erfolg: Meldung *„M1003: Drehzahl erreicht nach … ms“* in der Statuszeile.
- Nach **20 s** ohne Erfolg, oder wenn das Plugin nicht antwortet: **Programm wird gestoppt** und der Grund in der Statuszeile angezeigt.

Wartezeit und Abfrageintervall kannst du oben im Makro ändern (`timeoutMs`, `startDelayMs`, `pollMs`).

**In eigenen Makros:**

```csharp
object r = exec.Informplugin("Plugintest.dll", "atspeed");
bool drehzahlErreicht = (r is bool) && (bool)r;
```

**Zum Testen im MDI:** `S12000 M3` eingeben, danach `M1003`.

## 8. Postprozessor (Fusion 360)

Der passende Postprozessor liegt im Repository [UccncPostProcessor](https://github.com/constCharBusi/UccncPostProcessor). Er hat drei neue Eigenschaften:

| Eigenschaft | Werte | Ausgabe nach `S… M3` |
|---|---|---|
| Spindel: Warten nach M3/M4 | *Nicht warten* | nichts |
| | *Feste Wartezeit (G4)* | `G4 P5000` |
| | *Auf Drehzahl warten (Makro)* (Standard) | `M1003` |
| Spindel: Wartezeit [s] | Standard 5 | nur bei *Feste Wartezeit* |
| Spindel: M-Code des Warte-Makros | Standard 1003 | nur bei *Makro* |

Ohne installiertes M1003-Makro *Feste Wartezeit* wählen.

Ob UCCNC `G4 P` als Millisekunden auswertet, kannst du einmal mit `G4 P2000` im MDI prüfen. Das sollte 2 Sekunden dauern.

## 9. Fehlersuche

Gehe die Punkte der Reihe nach durch. Die Lösungshinweise stehen auch direkt im Log.

| Meldung im Log | Ursache / Lösung |
|---|---|
| `COMx existiert nicht oder ist nicht bereit` | Falscher COM-Port. Die vorhandenen Ports stehen im Log. Windows vergibt nach Updates oder an einem anderen USB-Steckplatz oft eine neue Nummer. |
| `COMx ist belegt` | PuTTY oder ein anderes Programm hat den Port offen. Schließen. |
| `keine Antwort innerhalb … ms` | Schnittstellenparameter passen nicht → **Einstellungen suchen**. Findet die Suche nichts: A/B tauschen, P2023 = 2 prüfen und den V20 aus- und einschalten. |
| `Pruefsumme falsch` / `unvollstaendige Antwort` | Baudrate oder Parität falsch, oder die Leitung ist gestört → *Einstellungen suchen*, Abschlusswiderstand und Schirm prüfen. |
| `Modbus-Ausnahme 2` | Verbindung OK, aber das Register ist nicht freigegeben → P0700 = 5, P1000 = 5 bzw. Makro Cn011. |
| `ZSW Bit 9 (PZD-Fuehrung) ist 0` | Der V20 nimmt keine Befehle über Modbus an → P0700 / P1000 prüfen. |
| `STOERUNG` | Fehlernummer am V20-Display ablesen und **Fehler quittieren** drücken. F72 = Modbus-Sollwertfehler, meist nach einer Verbindungsunterbrechung. |
| Spindel dreht, aber die Drehzahl stimmt nicht | *U/min bei 100 %* passt nicht zu P2000. |
| Fenster erscheint nicht | Plugin in UCCNC nicht aktiviert (*Enabled* und *Call startup*), oder die DLL wurde gegen .NET 2.0 gebaut. |

Wenn PuTTY den Adapter blinken lässt, funktioniert die Strecke PC → Adapter. Über Kabel und V20 sagt das nichts aus.

## 10. Technische Details

**Ablauf:**
- `Loop_event` (25 Hz) liest nur die UCCNC-Zustände und übergibt sie an den Modbus-Thread.
- Der Modbus-Thread sendet in jedem Zyklus (Standard 200 ms):
  1. STW schreiben (FC06, Register 40100)
  2. HSW schreiben (FC06, Register 40101)
  3. ZSW und HIW lesen (FC03, Register 40110–40111)
- Jede Antwort wird auf Länge, CRC und Ausnahmecodes geprüft.
- Beim Beenden von UCCNC wird *Spindel AUS* gesendet.

**Register:**

| Register | Modbus-Adresse | Inhalt |
|---|---|---|
| 40100 | 99 | STW – Steuerwort (schreiben) |
| 40101 | 100 | HSW – Hauptsollwert, 16384 = 100 % von P2000 (schreiben) |
| 40110 | 109 | ZSW – Zustandswort (lesen) |
| 40111 | 110 | HIW – Hauptistwert, 16384 = 100 % von P2000 (lesen) |

**Steuerwörter:**

| Zustand | STW |
|---|---|
| AUS | `0x047E` (1150) |
| EIN, Rechtslauf (M3) | `0x047F` (1151) |
| EIN, Linkslauf (M4) | `0x0C7F` (3199) |
| Fehler quittieren | zusätzlich Bit 7 (`0x0080`) für einen Zyklus |

**UCCNC:**

| Nummer | Bedeutung |
|---|---|
| LED 50 | Spindel CW |
| LED 51 | Spindel CCW |
| Feld 2451 | Solldrehzahl inkl. Override |

**Informplugin-Befehle** (`exec.Informplugin("Plugintest.dll", …)`):

| Nachricht | Rückgabe / Wirkung |
|---|---|
| `"atspeed"` | `true`/`false`: Drehzahl erreicht |
| `"ack"` | quittiert eine Störung |
| `"show"` | zeigt das Fenster |
| alles andere | Verbindungsstatus als Text |

## 11. Dateien im Repository

| Datei | Inhalt |
|---|---|
| `UCCNCplugin.cs` | Einstiegspunkt für UCCNC (Events, LEDs, Drehzahl) |
| `ModbusV20.cs` | Modbus-RTU-Kommunikation, Suche, Diagnose |
| `Settings.cs` | Einstellungen laden/speichern |
| `Logger.cs` | Log (Fenster und Datei) |
| `PluginForm*.cs` | Statusfenster mit Log |
| `ConfigForm*.cs` | Einstellungsdialog |
| `Makro/M1003.txt` | UCCNC-Makro „Warten bis Drehzahl erreicht“ |
| `PluginTest`, `PluginV1` | Alte Versionen des Plugins (Version 1, 2020) |
| `SinamicsV20` | Alternatives UCCNC-Makro für den eingebauten Modbus von UCCNC (2020) |
