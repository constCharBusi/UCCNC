using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Threading;

namespace Plugins
{
    /// <summary>
    /// Modbus-RTU-Kommunikation mit einem Siemens SINAMICS V20.
    /// Laeuft in einem eigenen Thread, damit die UCCNC-Schleife nie blockiert wird.
    ///
    /// V20 Register (Modbus-Adresse = Registernummer - 40001):
    ///   40100 (99)  STW  Steuerwort          (schreiben)
    ///   40101 (100) HSW  Hauptsollwert       (schreiben, 16384 = 100 % von P2000)
    ///   40110 (109) ZSW  Zustandswort        (lesen)
    ///   40111 (110) HIW  Hauptistwert        (lesen, 16384 = 100 % von P2000)
    /// </summary>
    public class ModbusV20
    {
        public const ushort RegSTW = 99;
        public const ushort RegHSW = 100;
        public const ushort RegZSW = 109;

        public const ushort StwOff = 0x047E;   // 1150: Bereit, AUS1
        public const ushort StwCW = 0x047F;    // 1151: EIN, Rechtslauf
        public const ushort StwCCW = 0x0C7F;   // 3199: EIN + Reversieren (Bit 11)
        public const ushort StwAckBit = 0x0080; // Bit 7: Fehlerquittierung (Flanke)

        public enum Result { Ok, Timeout, Incomplete, CrcError, WrongAnswer, ModbusException, PortError }

        // ---- Sollwerte (werden von Loop_event gesetzt) ----
        private volatile int desiredStw = StwOff;
        private volatile int desiredHsw = 0;
        private volatile bool ackRequested = false;
        private volatile int desiredChangeTick = 0;

        // ---- Istwerte (werden vom Fenster angezeigt) ----
        public volatile bool Connected = false;
        public volatile bool PortOpen = false;
        public volatile int LastZsw = -1;
        public volatile int LastHiw = 0;
        /// <summary>Environment.TickCount beim letzten erfolgreichen Lesen von ZSW/HIW.</summary>
        public volatile int LastReadTick = 0;
        public volatile int OkCount = 0;
        public volatile int ErrorCount = 0;
        public volatile string LastError = "";
        public volatile bool Scanning = false;

        /// <summary>Ergebnis der Einstellungssuche, null = nichts gefunden / noch nicht gesucht.</summary>
        public volatile Settings ScanFound = null;
        public volatile bool ScanFinished = false;

        private volatile Settings settings;
        private volatile bool reopenRequested = false;
        private volatile bool scanRequested = false;
        private volatile bool scanAbort = false;
        private volatile bool running = false;

        private SerialPort port;
        private Thread worker;
        private string lastOpenError = null;
        private bool echoWarned = false;

        public ModbusV20(Settings settings)
        {
            this.settings = settings;
        }

        public Settings CurrentSettings { get { return settings; } }

        public void Start()
        {
            if (running) return;
            running = true;
            worker = new Thread(WorkerLoop);
            worker.IsBackground = true;
            worker.Name = "SinamicsV20 Modbus";
            worker.Start();
        }

        public void Stop()
        {
            if (!running) return;
            running = false;
            scanAbort = true;
            try
            {
                if (worker != null && !worker.Join(3000))
                    Logger.Warn("Modbus-Thread hat sich nicht rechtzeitig beendet.");
            }
            catch (Exception) { }
        }

        public void ApplySettings(Settings newSettings)
        {
            newSettings.Sanitize();
            settings = newSettings;
            reopenRequested = true;
            Logger.Info("Neue Einstellungen: " + newSettings.Describe());
        }

        public void SetDesired(ushort stw, ushort hsw)
        {
            if (stw != desiredStw || hsw != desiredHsw)
                desiredChangeTick = Environment.TickCount;
            desiredStw = stw;
            desiredHsw = hsw;
        }

        public int DesiredStw { get { return desiredStw; } }
        public int DesiredHsw { get { return desiredHsw; } }

        /// <summary>
        /// Prueft, ob die Spindel ihre Solldrehzahl erreicht hat.
        /// Bedingungen: Verbindung OK, Istwert aktuell (juenger als 1 s), Spindel EIN,
        /// Umrichter laeuft, keine Stoerung und |Ist - Soll| innerhalb der Toleranz.
        /// </summary>
        public bool IsAtSpeed(double rpmAt100Percent, double tolerancePercent, out string reason)
        {
            if (!Connected) { reason = "keine Verbindung zum V20"; return false; }
            if (unchecked(Environment.TickCount - LastReadTick) > 1000) { reason = "Istwert veraltet"; return false; }
            if (unchecked(LastReadTick - desiredChangeTick) < 0) { reason = "neuer Sollwert noch nicht uebertragen"; return false; }
            int stw = desiredStw;
            int zsw = LastZsw;
            if ((stw & 0x0001) == 0) { reason = "Spindel ist nicht eingeschaltet (kein M3/M4)"; return false; }
            if (zsw < 0) { reason = "noch kein Zustandswort empfangen"; return false; }
            if ((zsw & 0x0008) != 0) { reason = "V20 meldet Stoerung"; return false; }
            if ((zsw & 0x0004) == 0) { reason = "V20 laeuft noch nicht"; return false; }

            double soll = desiredHsw * rpmAt100Percent / 16384.0;
            double ist = Math.Abs(LastHiw) * rpmAt100Percent / 16384.0;
            double tol = Math.Max(soll * tolerancePercent / 100.0, rpmAt100Percent * 0.01);
            if (Math.Abs(ist - soll) > tol)
            {
                reason = string.Format("Ist {0:0} U/min, Soll {1:0} U/min", ist, soll);
                return false;
            }
            reason = string.Format("Drehzahl erreicht: Ist {0:0} U/min, Soll {1:0} U/min", ist, soll);
            return true;
        }

        public void RequestAcknowledge()
        {
            ackRequested = true;
            Logger.Info("Fehlerquittierung angefordert.");
        }

        /// <summary>Startet die automatische Suche nach Baudrate/Paritaet/Adresse.</summary>
        public bool RequestScan()
        {
            if ((desiredStw & 0x0001) != 0)
            {
                Logger.Warn("Suche nicht moeglich, solange die Spindel eingeschaltet ist (M3/M4 aktiv).");
                return false;
            }
            ScanFound = null;
            ScanFinished = false;
            scanAbort = false;
            scanRequested = true;
            return true;
        }

        public void AbortScan()
        {
            scanAbort = true;
        }

        // =====================================================================
        // Worker
        // =====================================================================

        private void WorkerLoop()
        {
            Logger.Info("Modbus-Thread gestartet.");
            DateTime lastSummary = DateTime.Now;
            int errorsSinceSummary = 0;
            Result lastResult = Result.Ok;
            bool firstAttempt = true;
            int lastLoggedStw = -1;
            int lastLoggedZsw = -1;

            while (running)
            {
                try
                {
                    if (scanRequested)
                    {
                        scanRequested = false;
                        RunScan();
                        reopenRequested = true; // Port wieder mit den aktuellen Einstellungen oeffnen
                        firstAttempt = true;
                        continue;
                    }

                    if (reopenRequested)
                    {
                        reopenRequested = false;
                        ClosePort();
                        firstAttempt = true;
                    }

                    if (!EnsureOpen(settings))
                    {
                        Connected = false;
                        SleepInterruptible(2000);
                        continue;
                    }

                    Stopwatch cycle = Stopwatch.StartNew();
                    Settings s = settings;

                    int snapshotTick = Environment.TickCount;
                    ushort stw = (ushort)desiredStw;
                    bool ackThisCycle = false;
                    if (ackRequested)
                    {
                        ackRequested = false;
                        ackThisCycle = true;
                        stw = (ushort)(stw | StwAckBit);
                    }
                    ushort hsw = (ushort)desiredHsw;

                    if (stw != lastLoggedStw && !ackThisCycle)
                    {
                        Logger.Info(string.Format("Sende Steuerwort STW = 0x{0:X4} ({1}) {2}", stw, stw, DescribeStw(stw)));
                        lastLoggedStw = stw;
                    }

                    byte[] answer;
                    Result r1 = Transact(s, BuildWrite(s.SlaveAddress, RegSTW, stw), 8, out answer);
                    Result r2 = Result.Ok, r3 = Result.Ok;
                    if (r1 == Result.Ok)
                    {
                        Pause();
                        r2 = Transact(s, BuildWrite(s.SlaveAddress, RegHSW, hsw), 8, out answer);
                        Pause();
                        r3 = Transact(s, BuildRead(s.SlaveAddress, RegZSW, 2), 5 + 4, out answer);
                        if (r3 == Result.Ok)
                        {
                            int zsw = (answer[3] << 8) | answer[4];
                            int hiw = (short)((answer[5] << 8) | answer[6]);
                            LastZsw = zsw;
                            LastHiw = hiw;
                            LastReadTick = snapshotTick;
                            if (zsw != lastLoggedZsw)
                            {
                                Logger.Info(string.Format("Zustandswort ZSW = 0x{0:X4}: {1}", zsw, DescribeZsw(zsw)));
                                if ((zsw & 0x0008) != 0)
                                    Logger.Warn("Umrichter meldet STOERUNG. Fehlernummer am V20-Display ablesen (z.B. F72 = Modbus-Sollwertfehler) und mit 'Fehler quittieren' zuruecksetzen.");
                                if ((zsw & 0x0200) == 0)
                                    Logger.Warn("ZSW Bit 9 (PZD-Fuehrung) ist 0. Der V20 nimmt evtl. keine Befehle ueber Modbus an: P0700 = 5 und P1000 = 5 pruefen (Makro Cn011).");
                                lastLoggedZsw = zsw;
                            }
                        }
                    }

                    Result worst = r1 != Result.Ok ? r1 : (r2 != Result.Ok ? r2 : r3);
                    if (worst == Result.Ok)
                    {
                        OkCount++;
                        if (!Connected)
                        {
                            Logger.Info("Verbindung zum V20 OK (" + s.Describe() + ").");
                            Connected = true;
                        }
                        errorsSinceSummary = 0;
                    }
                    else
                    {
                        ErrorCount++;
                        errorsSinceSummary++;
                        bool stateChanged = Connected || firstAttempt || worst != lastResult;
                        if (stateChanged)
                        {
                            Logger.Error("Kommunikation fehlgeschlagen: " + LastError);
                            LogHints(worst, s);
                            lastSummary = DateTime.Now;
                        }
                        else if ((DateTime.Now - lastSummary).TotalSeconds >= 15)
                        {
                            Logger.Warn(string.Format("Weiterhin keine gueltige Antwort ({0} Fehler in den letzten 15 s). Letzter Fehler: {1}", errorsSinceSummary, LastError));
                            lastSummary = DateTime.Now;
                            errorsSinceSummary = 0;
                        }
                        Connected = false;
                    }
                    lastResult = worst;
                    firstAttempt = false;

                    int rest = s.CycleMs - (int)cycle.ElapsedMilliseconds;
                    if (rest > 0) SleepInterruptible(rest);
                }
                catch (Exception ex)
                {
                    Logger.Error("Unerwarteter Fehler im Modbus-Thread: " + ex.GetType().Name + ": " + ex.Message);
                    ClosePort();
                    SleepInterruptible(2000);
                }
            }

            // Beim Beenden Spindel sicher ausschalten
            try
            {
                if (port != null && port.IsOpen)
                {
                    byte[] answer;
                    Result r = Transact(settings, BuildWrite(settings.SlaveAddress, RegSTW, StwOff), 8, out answer);
                    Logger.Info("Beim Beenden Spindel AUS gesendet: " + r);
                }
            }
            catch (Exception) { }
            ClosePort();
            Logger.Info("Modbus-Thread beendet.");
        }

        private void LogHints(Result r, Settings s)
        {
            switch (r)
            {
                case Result.Timeout:
                    Logger.Warn("Keine Antwort vom V20. Moegliche Ursachen:");
                    Logger.Warn("  1. Schnittstellenparameter im V20 passen nicht (P2010 Baudrate, P2034 Paritaet, P2035 Stoppbits, P2021 Adresse). Plugin erwartet: " + s.Describe());
                    Logger.Warn("     -> Mit 'Einstellungen suchen' automatisch pruefen lassen.");
                    Logger.Warn("  2. Modbus im V20 nicht aktiv: P2023 = 2 (Modbus), danach V20 komplett aus- und wieder einschalten. Makro Cn011 setzt die Grundeinstellungen.");
                    Logger.Warn("  3. Verdrahtung: RS485 A/B (P+/N-) vertauscht, Masse fehlt, Abschlusswiderstand.");
                    Logger.Warn("  4. Falscher COM-Port (der USB-Adapter kann nach Updates eine neue Nummer bekommen).");
                    break;
                case Result.Incomplete:
                case Result.CrcError:
                case Result.WrongAnswer:
                    Logger.Warn("Es kommen Daten an, aber fehlerhaft. Meist stimmen Baudrate oder Paritaet nicht, oder die Leitung ist gestoert.");
                    Logger.Warn("  -> 'Einstellungen suchen' ausfuehren, Abschlusswiderstand und Schirmung pruefen.");
                    break;
                case Result.ModbusException:
                    Logger.Warn("Der V20 antwortet, lehnt den Befehl aber ab. Die Verbindung selbst funktioniert also.");
                    Logger.Warn("  -> Pruefen, ob Register 40100/40101 freigegeben sind (P0700 = 5, P1000 = 5, Makro Cn011).");
                    break;
                case Result.PortError:
                    Logger.Warn("Fehler am COM-Port selbst. USB-Adapter abgezogen?");
                    break;
            }
        }

        // =====================================================================
        // Automatische Suche
        // =====================================================================

        private void RunScan()
        {
            Scanning = true;
            Connected = false;
            ClosePort();
            Settings basis = settings.Clone();
            int[] bauds = new int[] { 9600, 19200, 38400, 57600, 115200 };
            Parity[] parities = new Parity[] { Parity.None, Parity.Even, Parity.Odd };
            Logger.Info("=== Suche gestartet auf " + basis.ComPort + ": Baudraten 9600-115200, Paritaet N/E/O, Adressen 1-10 ===");
            Logger.Info("Waehrend der Suche werden keine Spindelbefehle gesendet.");

            try
            {
                foreach (int baud in bauds)
                {
                    foreach (Parity par in parities)
                    {
                        if (scanAbort || !running) { Logger.Info("Suche abgebrochen."); return; }
                        Settings test = basis.Clone();
                        test.BaudRate = baud;
                        test.Parity = par;
                        test.StopBits = StopBits.One;
                        test.ResponseTimeoutMs = 150;
                        test.VerboseLog = false;
                        ClosePort();
                        if (!EnsureOpen(test)) { Logger.Error("Suche abgebrochen, COM-Port laesst sich nicht oeffnen."); return; }
                        Logger.Info(string.Format("  pruefe {0} Baud, Paritaet {1} ...", baud, Settings.ParityText(par)));
                        bool garbage = false;
                        for (byte addr = 1; addr <= 10; addr++)
                        {
                            if (scanAbort || !running) { Logger.Info("Suche abgebrochen."); return; }
                            test.SlaveAddress = addr;
                            byte[] answer;
                            Result r = Transact(test, BuildRead(addr, RegZSW, 1), 5 + 2, out answer);
                            if (r == Result.Ok || r == Result.ModbusException)
                            {
                                test.ResponseTimeoutMs = basis.ResponseTimeoutMs;
                                test.VerboseLog = basis.VerboseLog;
                                Logger.Info("=== GEFUNDEN: V20 antwortet mit " + test.Describe() + " ===");
                                ScanFound = test;
                                return;
                            }
                            if (r == Result.CrcError || r == Result.Incomplete || r == Result.WrongAnswer)
                                garbage = true;
                            Pause();
                        }
                        if (garbage)
                            Logger.Info(string.Format("    bei {0} Baud / {1} kamen Daten an, aber ungueltig.", baud, Settings.ParityText(par)));
                    }
                }
                Logger.Warn("=== Suche beendet: kein V20 gefunden. ===");
                Logger.Warn("Wenn PuTTY den Adapter blinken laesst, funktioniert USB->Adapter. Dann liegt es am RS485-Kabel (A/B tauschen!) oder am V20 (P2023 = 2, danach aus/einschalten).");
            }
            finally
            {
                ClosePort();
                Scanning = false;
                ScanFinished = true;
            }
        }

        // =====================================================================
        // Serielle Schnittstelle
        // =====================================================================

        private bool EnsureOpen(Settings s)
        {
            if (port != null && port.IsOpen) return true;
            try
            {
                port = new SerialPort(s.ComPort, s.BaudRate, s.Parity, 8, s.StopBits);
                port.Handshake = Handshake.None;
                port.ReadTimeout = s.ResponseTimeoutMs;
                port.WriteTimeout = 500;
                port.DtrEnable = false;
                port.RtsEnable = false;
                port.Open();
                PortOpen = true;
                lastOpenError = null;
                Logger.Info("COM-Port geoeffnet: " + s.Describe());
                return true;
            }
            catch (Exception ex)
            {
                PortOpen = false;
                string msg;
                if (ex is UnauthorizedAccessException)
                    msg = s.ComPort + " ist belegt. Laeuft noch PuTTY oder ein anderes Programm auf diesem Port? Bitte schliessen.";
                else if (ex is IOException || ex is ArgumentException)
                    msg = s.ComPort + " existiert nicht oder ist nicht bereit (" + ex.Message + ").";
                else
                    msg = s.ComPort + " kann nicht geoeffnet werden: " + ex.GetType().Name + ": " + ex.Message;
                if (msg != lastOpenError)
                {
                    Logger.Error(msg);
                    Logger.Info("Vorhandene COM-Ports: " + AvailablePorts());
                    lastOpenError = msg;
                }
                LastError = msg;
                ClosePort();
                return false;
            }
        }

        private void ClosePort()
        {
            try
            {
                if (port != null)
                {
                    if (port.IsOpen) port.Close();
                    port.Dispose();
                }
            }
            catch (Exception) { }
            port = null;
            PortOpen = false;
        }

        public static string AvailablePorts()
        {
            try
            {
                string[] names = SerialPort.GetPortNames();
                if (names.Length == 0) return "(keine)";
                Array.Sort(names);
                return string.Join(", ", names);
            }
            catch (Exception ex)
            {
                return "(Fehler: " + ex.Message + ")";
            }
        }

        private void SleepInterruptible(int ms)
        {
            int waited = 0;
            while (running && !scanRequested && !reopenRequested && waited < ms)
            {
                Thread.Sleep(20);
                waited += 20;
            }
        }

        /// <summary>Kurze Pause zwischen zwei Telegrammen (Modbus RTU braucht mind. 3,5 Zeichen Ruhe).</summary>
        private static void Pause()
        {
            Thread.Sleep(10);
        }

        /// <summary>
        /// Sendet eine Anfrage und wartet auf die Antwort.
        /// expectedLength = Laenge der normalen Antwort inkl. CRC.
        /// </summary>
        private Result Transact(Settings s, byte[] request, int expectedLength, out byte[] answer)
        {
            answer = new byte[256];
            int received = 0;
            try
            {
                port.DiscardInBuffer();
                port.Write(request, 0, request.Length);
                if (s.VerboseLog) Logger.Debug("TX " + Logger.ToHex(request, request.Length));

                Stopwatch sw = Stopwatch.StartNew();
                int needed = expectedLength;
                while (received < needed)
                {
                    int remaining = s.ResponseTimeoutMs - (int)sw.ElapsedMilliseconds;
                    if (remaining <= 0) break;
                    port.ReadTimeout = remaining;
                    int n;
                    try { n = port.Read(answer, received, needed - received); }
                    catch (TimeoutException) { break; }
                    received += n;

                    // Fehlerantwort (Funktionscode + 0x80) ist nur 5 Bytes lang
                    if (received >= 2 && (answer[1] & 0x80) != 0) needed = 5;

                    // Manche USB-RS485-Adapter senden das eigene Telegramm zurueck (Echo).
                    // Bei einer Leseanfrage ist das erkennbar: das 3. Byte muesste die Byteanzahl sein.
                    if (request[1] == 0x03 && needed == expectedLength && received >= 3
                        && (answer[1] & 0x80) == 0 && answer[2] != request[5] * 2)
                    {
                        needed = request.Length + expectedLength;
                    }
                    if (needed > expectedLength && received >= request.Length && StartsWith(answer, request))
                    {
                        if (!echoWarned)
                        {
                            Logger.Warn("Der Adapter gibt das gesendete Telegramm als Echo zurueck. Wird ignoriert.");
                            echoWarned = true;
                        }
                        Array.Copy(answer, request.Length, answer, 0, received - request.Length);
                        received -= request.Length;
                        needed = expectedLength;
                    }
                }
            }
            catch (TimeoutException)
            {
                LastError = "Schreib-Timeout am COM-Port";
                return Result.PortError;
            }
            catch (Exception ex)
            {
                LastError = "COM-Port Fehler: " + ex.GetType().Name + ": " + ex.Message;
                ClosePort();
                return Result.PortError;
            }

            if (s.VerboseLog)
                Logger.Debug("RX " + (received > 0 ? Logger.ToHex(answer, received) : "(nichts)"));

            string what = DescribeRequest(request);
            if (received == 0)
            {
                LastError = what + ": keine Antwort innerhalb " + s.ResponseTimeoutMs + " ms";
                return Result.Timeout;
            }
            if (received >= 5 && (answer[1] & 0x80) != 0)
            {
                if (!CheckCrc(answer, 5))
                {
                    LastError = what + ": Fehlerantwort mit falscher Pruefsumme: " + Logger.ToHex(answer, received);
                    return Result.CrcError;
                }
                LastError = what + ": V20 meldet Modbus-Ausnahme " + answer[2] + " (" + ExceptionText(answer[2]) + ")";
                return Result.ModbusException;
            }
            if (received < expectedLength)
            {
                LastError = what + ": unvollstaendige Antwort (" + received + " von " + expectedLength + " Bytes): " + Logger.ToHex(answer, received);
                return Result.Incomplete;
            }
            if (!CheckCrc(answer, expectedLength))
            {
                LastError = what + ": Pruefsumme falsch: " + Logger.ToHex(answer, received);
                return Result.CrcError;
            }
            if (answer[0] != request[0] || answer[1] != request[1])
            {
                LastError = what + ": Antwort passt nicht zur Anfrage: " + Logger.ToHex(answer, received);
                return Result.WrongAnswer;
            }
            return Result.Ok;
        }

        private static bool StartsWith(byte[] data, byte[] prefix)
        {
            for (int i = 0; i < prefix.Length; i++)
                if (data[i] != prefix[i]) return false;
            return true;
        }

        // =====================================================================
        // Telegramme
        // =====================================================================

        public static byte[] BuildWrite(byte slave, ushort register, ushort value)
        {
            byte[] f = new byte[8];
            f[0] = slave;
            f[1] = 0x06;
            f[2] = (byte)(register >> 8);
            f[3] = (byte)register;
            f[4] = (byte)(value >> 8);
            f[5] = (byte)value;
            AppendCrc(f);
            return f;
        }

        public static byte[] BuildRead(byte slave, ushort register, ushort count)
        {
            byte[] f = new byte[8];
            f[0] = slave;
            f[1] = 0x03;
            f[2] = (byte)(register >> 8);
            f[3] = (byte)register;
            f[4] = (byte)(count >> 8);
            f[5] = (byte)count;
            AppendCrc(f);
            return f;
        }

        public static ushort Crc16(byte[] data, int length)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < length; i++)
            {
                crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0) crc = (ushort)((crc >> 1) ^ 0xA001);
                    else crc = (ushort)(crc >> 1);
                }
            }
            return crc;
        }

        private static void AppendCrc(byte[] frame)
        {
            ushort crc = Crc16(frame, frame.Length - 2);
            frame[frame.Length - 2] = (byte)(crc & 0xFF);
            frame[frame.Length - 1] = (byte)(crc >> 8);
        }

        private static bool CheckCrc(byte[] data, int length)
        {
            if (length < 4) return false;
            ushort crc = Crc16(data, length - 2);
            return data[length - 2] == (byte)(crc & 0xFF) && data[length - 1] == (byte)(crc >> 8);
        }

        private static string DescribeRequest(byte[] r)
        {
            int reg = (r[2] << 8) | r[3];
            string name = reg == RegSTW ? "STW" : reg == RegHSW ? "HSW" : reg == RegZSW ? "ZSW" : reg.ToString();
            return (r[1] == 0x06 ? "Schreiben " : "Lesen ") + name + " (Register " + (40001 + reg) + ")";
        }

        private static string ExceptionText(byte code)
        {
            switch (code)
            {
                case 1: return "Funktion nicht erlaubt";
                case 2: return "Registeradresse ungueltig";
                case 3: return "Wert ungueltig";
                case 4: return "Geraetefehler";
                case 6: return "Geraet beschaeftigt";
                default: return "unbekannt";
            }
        }

        public static string DescribeStw(int stw)
        {
            if ((stw & 0x0001) == 0) return "(AUS)";
            return (stw & 0x0800) != 0 ? "(EIN, Linkslauf)" : "(EIN, Rechtslauf)";
        }

        public static string DescribeZsw(int zsw)
        {
            if (zsw < 0) return "-";
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            if ((zsw & 0x0001) != 0) sb.Append("einschaltbereit, ");
            if ((zsw & 0x0002) != 0) sb.Append("betriebsbereit, ");
            if ((zsw & 0x0004) != 0) sb.Append("Betrieb/laeuft, ");
            if ((zsw & 0x0008) != 0) sb.Append("STOERUNG, ");
            if ((zsw & 0x0040) != 0) sb.Append("Einschaltsperre, ");
            if ((zsw & 0x0080) != 0) sb.Append("Warnung, ");
            if ((zsw & 0x0200) != 0) sb.Append("PZD-Fuehrung, ");
            if ((zsw & 0x4000) != 0) sb.Append("Rechtslauf, ");
            if (sb.Length == 0) return "keine Bits gesetzt";
            return sb.ToString(0, sb.Length - 2);
        }
    }
}
