using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Forms;
using System.Xml.Linq;

// Arnés local ES-003: mide saltos en pausa (reloj y primer cuadro correcto en
// vistas previas y salidas de ensayo) y también sirve de base al ensayo largo.
class Harness {
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr lp);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder sb, int n);
    [DllImport("user32.dll")] static extern int GetWindowTextLength(IntPtr h);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h, ref POINT p);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
    delegate bool EnumProc(IntPtr h, IntPtr lp);
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential)] struct POINT { public int X, Y; }

    static readonly Dictionary<string, string> opt = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    static Process app;
    static IntPtr hMain, hBg, hSub;
    static AutomationElement root;
    static bool isNewUI;
    static Stopwatch clock = new Stopwatch();
    static StringBuilder log = new StringBuilder();
    static object debugLock = new object(); static int debugSaved = 0;

    static string O(string k, string d = "") { string v; return opt.TryGetValue(k, out v) ? v : d; }
    static void Log(string s) { Console.WriteLine(s); log.AppendLine(s); }

    static int Main(string[] args) {
        foreach (string a in args) {
            int eq = a.IndexOf('=');
            if (eq > 0) opt[a.Substring(0, eq).TrimStart('-')] = a.Substring(eq + 1);
        }
        string mode = O("mode", "jumps").ToLowerInvariant();
        string exe = Path.GetFullPath(O("exe"));
        string label = O("label", "prueba");
        string work = Path.GetFullPath(O("work", Path.Combine(Path.GetTempPath(), "es003")));
        Directory.CreateDirectory(work);
        isNewUI = !label.StartsWith("base", StringComparison.OrdinalIgnoreCase);
        try {
            if (!Launch(exe, label, work)) return 2;
            if (mode == "jumps") return DoJumps(label, work);
            if (mode == "long") return DoLong(label, work);
            Log("modo desconocido: " + mode); return 2;
        } catch (Exception ex) {
            Log("ERROR: " + ex);
            return 1;
        } finally {
            try {
                if (app != null && !app.HasExited) {
                    if (hMain != IntPtr.Zero) PostMessage(hMain, 0x0010, IntPtr.Zero, IntPtr.Zero);
                    if (!app.WaitForExit(3000)) app.Kill();
                }
            } catch { }
            try { File.AppendAllText(Path.Combine(work, "arnes-" + label + ".txt"), log.ToString()); } catch { }
        }
    }

    static bool Launch(string exe, string label, string work) {
        string fondo = O("fondo"), sub = O("sub");
        string personal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EscenaSync", "montaje.xml");
        string config = Path.Combine(work, "config-" + label + ".xml");
        var psi = new ProcessStartInfo(exe) { UseShellExecute = false };
        if (isNewUI) {
            if (File.Exists(config)) File.Delete(config);
            string topo = Topology();
            new XElement("montaje", new XAttribute("pantallas", topo),
                new XElement("fondo", fondo), new XElement("subtitulos", sub),
                new XElement("centro", ""), new XElement("lateral1", ""), new XElement("lateral2", ""),
                new XElement("silencio", false)).Save(config);
            psi.EnvironmentVariables["ESCENASYNC_CONFIG"] = config;
        } else {
            if (File.Exists(personal)) {
                Log("ABORTADO: existe configuración personal " + personal + "; use otro entorno o muévala con cuidado.");
                return false;
            }
        }
        app = Process.Start(psi);
        clock.Start();
        hMain = WaitWindow(app.Id, "EscenaSync", 12000);
        if (hMain == IntPtr.Zero) { Log("ERROR: no apareció la ventana principal"); return false; }
        root = AutomationElement.FromHandle(hMain);
        if (!isNewUI) {
            var edits = root.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit));
            if (edits.Count < 2) { Log("ERROR: base 0.2 no mostró dos campos de archivo"); return false; }
            SetValuePattern(edits[0], fondo);
            SetValuePattern(edits[1], sub);
            Thread.Sleep(150);
        }
        string prepName = isNewUI ? "Probar en ventanas" : "Ensayo en ventanas";
        if (!Invoke(prepName, 6000)) { Log("ERROR: no encontré botón " + prepName); return false; }
        string playName = isNewUI ? "Reproducir" : "Reproducir ambos";
        var readySw = Stopwatch.StartNew();
        while (readySw.ElapsedMilliseconds < 20000) {
            var b = FindButton(playName);
            if (b != null && b.Current.IsEnabled) break;
            Thread.Sleep(150);
        }
        var readyBtn = FindButton(playName);
        if (readyBtn == null || !readyBtn.Current.IsEnabled) {
            Log("ERROR: los videos no quedaron listos"); return false;
        }
        hBg = WaitWindow(app.Id, "Fondos", 5000);
        hSub = WaitWindow(app.Id, "Subtítulos", 5000);
        if (hBg == IntPtr.Zero || hSub == IntPtr.Zero) { Log("ERROR: no aparecieron salidas de ensayo"); return false; }
        // Mover la ventana principal al origen y las salidas de ensayo a la derecha
        // para que la captura de pantalla de las vistas previas no se solape.
        SetWindowPos(hMain, IntPtr.Zero, 0, 0, 0, 0, 0x0001 | 0x0004 | 0x0010);
        Thread.Sleep(350);
        RECT mr; GetWindowRect(hMain, out mr);
        SetWindowPos(hBg, IntPtr.Zero, mr.R + 18, 70, 0, 0, 0x0001 | 0x0004 | 0x0010);
        SetWindowPos(hSub, IntPtr.Zero, mr.R + 18, 330, 0, 0, 0x0001 | 0x0004 | 0x0010);
        Thread.Sleep(250);
        if (O("debug", "0") == "1") {
            var dbg = Capture(hMain);
            if (dbg != null) {
                using (var bmp = new Bitmap(dbg.W, dbg.H, PixelFormat.Format24bppRgb)) {
                    var d = bmp.LockBits(new Rectangle(0, 0, dbg.W, dbg.H), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                    for (int y = 0; y < dbg.H; y++) Marshal.Copy(dbg.Data, y * dbg.Stride, new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), dbg.W * 3);
                    bmp.UnlockBits(d);
                    bmp.Save(Path.Combine(work, "main-debug-" + label + ".png"), ImageFormat.Png);
                }
                Log("debug main captured " + dbg.W + "x" + dbg.H);
            }
        }
        Log("listo app=" + label + " newUI=" + isNewUI + " main=" + mr.R + "x" + mr.B);
        return true;
    }

    static string Topology() {
        var screens = Screen.AllScreens.OrderBy(s => s.DeviceName).ToArray();
        return string.Join("|", screens.Select(s => string.Format(CultureInfo.InvariantCulture, "{0}:{1},{2},{3},{4}:{5}",
            s.DeviceName, s.Bounds.X, s.Bounds.Y, s.Bounds.Width, s.Bounds.Height, s.Primary)));
    }

    static IntPtr enumFound; static int enumPid; static string enumTitle;
    static bool EnumCb(IntPtr h, IntPtr lp) {
        uint p; GetWindowThreadProcessId(h, out p);
        if (p != (uint)enumPid || !IsWindowVisible(h)) return true;
        int n = GetWindowTextLength(h); if (n <= 0) return true;
        var sb = new StringBuilder(n + 2); GetWindowText(h, sb, sb.Capacity);
        string t = sb.ToString();
        if (t.IndexOf(enumTitle, StringComparison.OrdinalIgnoreCase) >= 0) { enumFound = h; return false; }
        return true;
    }
    static IntPtr WaitWindow(int pid, string titlePart, int timeoutMs) {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs) {
            enumFound = IntPtr.Zero; enumPid = pid; enumTitle = titlePart;
            EnumWindows(new EnumProc(EnumCb), IntPtr.Zero);
            if (enumFound != IntPtr.Zero) return enumFound;
            Thread.Sleep(100);
        }
        return IntPtr.Zero;
    }
    static bool SetValuePattern(AutomationElement e, string value) {
        try {
            var p = (ValuePattern)e.GetCurrentPattern(ValuePattern.Pattern);
            p.SetValue(value);
            return true;
        } catch { return false; }
    }

    static AutomationElement FindButton(string name) {
        var all = root.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
        foreach (AutomationElement e in all) if (e.Current.Name == name) return e;
        return null;
    }
    static bool Invoke(string name, int timeoutMs = 3000) {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs) {
            var b = FindButton(name);
            if (b != null) {
                try {
                    var p = (InvokePattern)b.GetCurrentPattern(InvokePattern.Pattern);
                    p.Invoke(); return true;
                } catch { }
            }
            Thread.Sleep(80);
        }
        return false;
    }
    static AutomationElement FindSlider() {
        var all = root.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Slider));
        foreach (AutomationElement e in all) if (e.Current.IsEnabled) return e;
        return null;
    }
    static bool SetSlider(double value, out double callMs) {
        callMs = -1;
        var s = FindSlider();
        if (s == null) return false;
        try {
            var p = (RangeValuePattern)s.GetCurrentPattern(RangeValuePattern.Pattern);
            var sw = Stopwatch.StartNew();
            p.SetValue(value);
            callMs = sw.Elapsed.TotalMilliseconds;
            return true;
        } catch { return false; }
    }
    static double ReadClockSeconds() {
        var texts = root.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
        int total = -1; var cands = new List<int>();
        foreach (AutomationElement t in texts) {
            string v = t.Current.Name ?? "";
            var m = System.Text.RegularExpressions.Regex.Match(v, @"^(\d\d):(\d\d):(\d\d) / (\d\d):(\d\d):(\d\d)$");
            if (m.Success) return int.Parse(m.Groups[1].Value) * 3600 + int.Parse(m.Groups[2].Value) * 60 + int.Parse(m.Groups[3].Value);
            var tm = System.Text.RegularExpressions.Regex.Match(v, @"^/ (\d\d):(\d\d):(\d\d)$");
            if (tm.Success) total = int.Parse(tm.Groups[1].Value) * 3600 + int.Parse(tm.Groups[2].Value) * 60 + int.Parse(tm.Groups[3].Value);
            var cm = System.Text.RegularExpressions.Regex.Match(v, @"^(\d\d):(\d\d):(\d\d)$");
            if (cm.Success) cands.Add(int.Parse(cm.Groups[1].Value) * 3600 + int.Parse(cm.Groups[2].Value) * 60 + int.Parse(cm.Groups[3].Value));
        }
        foreach (int c in cands) if (c != total) return c;
        return -1;
    }

    // ---------- captura y decodificación de código de barras ----------
    class Shot { public int W, H, Stride; public byte[] Data; }
    static Shot Capture(IntPtr hwnd) {
        RECT cr; GetClientRect(hwnd, out cr);
        int w = cr.R, h = cr.B;
        if (w <= 0 || h <= 0) return null;
        POINT p = new POINT(); p.X = 0; p.Y = 0; ClientToScreen(hwnd, ref p);
        using (var bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb)) {
            using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(p.X, p.Y, 0, 0, new Size(w, h), CopyPixelOperation.SourceCopy);
            var d = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try {
                var s = new Shot { W = w, H = h, Stride = d.Stride, Data = new byte[d.Stride * h] };
                Marshal.Copy(d.Scan0, s.Data, 0, s.Data.Length);
                return s;
            } finally { bmp.UnlockBits(d); }
        }
    }
    static bool IsMarker(byte b, byte g, byte r, bool magenta) {
        if (magenta) return r > 110 && b > 110 && g < r * 0.55 && g < b * 0.55;
        return g > 95 && r < g * 0.55 && b < g * 0.55;
    }
    static Rectangle FindMarker(Shot s, bool magenta, Rectangle search) {
        int y0 = Math.Max(0, search.Top), y1 = Math.Min(s.H, search.Bottom);
        int x0 = Math.Max(0, search.Left), x1 = Math.Min(s.W, search.Right);
        int sw = x1 - x0, sh = y1 - y0;
        if (sw <= 0 || sh <= 0) return Rectangle.Empty;
        int[] rows = new int[sh], cols = new int[sw];
        for (int y = y0; y < y1; y++) {
            int off = y * s.Stride;
            for (int x = x0; x < x1; x++) {
                if (IsMarker(s.Data[off + x * 3], s.Data[off + x * 3 + 1], s.Data[off + x * 3 + 2], magenta)) {
                    rows[y - y0]++; cols[x - x0]++;
                }
            }
        }
        int maxRow = 0, maxCol = 0;
        foreach (int v in rows) if (v > maxRow) maxRow = v;
        foreach (int v in cols) if (v > maxCol) maxCol = v;
        if (maxRow < 60 || maxCol < 60) return Rectangle.Empty;
        int minY = -1, maxY = -1, minX = -1, maxX = -1;
        for (int i = 0; i < sh; i++) if (rows[i] >= maxRow / 2) { if (minY < 0) minY = y0 + i; maxY = y0 + i; }
        for (int i = 0; i < sw; i++) if (cols[i] >= maxCol / 2) { if (minX < 0) minX = x0 + i; maxX = x0 + i; }
        if (minX < 0 || minY < 0) return Rectangle.Empty;
        int w = maxX - minX + 1, h = maxY - minY + 1;
        if (w < 60 || h < 30) return Rectangle.Empty;
        double aspect = (double)w / h;
        if (aspect < 1.45 || aspect > 2.1) return Rectangle.Empty;
        return new Rectangle(minX, minY, w, h);
    }
    static int DecodeFrame(Shot s, bool magenta, Rectangle search) {
        if (s == null) return -1;
        Rectangle vr = FindMarker(s, magenta, search);
        if (vr.IsEmpty) return -1;
        int frame = 0;
        for (int bit = 0; bit < 20; bit++) {
            int x = vr.X + (int)((bit + 0.5) * vr.Width / 20.0);
            int y = vr.Y + (int)(1020.0 * vr.Height / 1080.0);
            double sum = 0; int n = 0;
            for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) {
                int xx = x + dx, yy = y + dy;
                if (xx < 0 || yy < 0 || xx >= s.W || yy >= s.H) continue;
                int off = yy * s.Stride + xx * 3;
                sum += 0.0722 * s.Data[off] + 0.7152 * s.Data[off + 1] + 0.2126 * s.Data[off + 2];
                n++;
            }
            if (n > 0 && sum / n > 110) frame |= (1 << bit);
        }
        if (frame > 1500000) return -1;
        return frame;
    }
    struct Frames { public int PrevBg, PrevSub, OutBg, OutSub; }
    static Frames Sample() {
        var f = new Frames { PrevBg = -1, PrevSub = -1, OutBg = -1, OutSub = -1 };
        Shot outBg = Capture(hBg); f.OutBg = DecodeFrame(outBg, false, new Rectangle(0, 0, outBg.W, outBg.H));
        Shot outSub = Capture(hSub); f.OutSub = DecodeFrame(outSub, true, new Rectangle(0, 0, outSub.W, outSub.H));
        if (isNewUI) {
            Shot main = Capture(hMain);
            int xw = (int)(0.32 * main.W);
            f.PrevBg = DecodeFrame(main, false, new Rectangle(0, (int)(0.22 * main.H), xw, (int)(0.36 * main.H)));
            f.PrevSub = DecodeFrame(main, true, new Rectangle(0, (int)(0.54 * main.H), xw, (int)(0.34 * main.H)));
            if (O("debug", "0") == "1" && main != null) {
                lock (debugLock) {
                    if (debugSaved < 3) {
                        debugSaved++;
                        using (var bmp = new Bitmap(main.W, main.H, PixelFormat.Format24bppRgb)) {
                            var d = bmp.LockBits(new Rectangle(0, 0, main.W, main.H), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                            for (int y = 0; y < main.H; y++) Marshal.Copy(main.Data, y * main.Stride, new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), main.W * 3);
                            bmp.UnlockBits(d);
                            bmp.Save(Path.Combine(Path.GetTempPath(), "es003", "jump-debug-" + debugSaved + ".png"), ImageFormat.Png);
                        }
                    }
                }
            }
        } else {
            // En base 0.2 las ventanas de ensayo son a la vez previews y salidas.
            f.PrevBg = f.OutBg; f.PrevSub = f.OutSub;
        }
        return f;
    }

    static int DoJumps(string label, string work) {
        var targets = O("jumps", "75,15,45,5,60,0").Split(',').Select(x => double.Parse(x.Trim(), CultureInfo.InvariantCulture)).ToArray();
        int timeout = int.Parse(O("timeout", "8000"));
        int fps = 30;
        string csv = Path.Combine(work, "saltos-" + label + ".csv");
        string tracePath = Path.Combine(work, "trazas-" + label + ".csv");
        File.WriteAllText(csv, "label,canal_destino,objetivo_s,cuadro_objetivo,tiempo_reloj_ms,llamada_setvalue_ms,prev_fondo_ms,prev_sub_ms,out_fondo_ms,out_sub_ms,todos_ms,estable,notas\n", new UTF8Encoding(false));
        File.WriteAllText(tracePath, "objetivo_s,paso_ms,prev_fondo,prev_sub,out_fondo,out_sub\n", new UTF8Encoding(false));
        // Preparar: reproducir un momento para revelar salidas y luego pausar e ir a Inicio.
        string playName = isNewUI ? "Reproducir" : "Reproducir ambos";
        Invoke(playName); Thread.Sleep(1400);
        Invoke("Pausar"); Thread.Sleep(350);
        Invoke("Inicio"); Thread.Sleep(900);
        var traceAll = new StringBuilder();
        foreach (double target in targets) {
            int tf = (int)Math.Round(target * fps);
            double tClockMs = -1, setCallMs = -1;
            if (!SetSlider(target, out setCallMs)) { Log("ERROR: slider no admite RangeValue.SetValue"); return 3; }
            long t0 = clock.ElapsedMilliseconds;
            // Reloj: leer una vez el texto de UIA (el salto actualiza el reloj en el hilo UI).
            double c = ReadClockSeconds();
            tClockMs = clock.ElapsedMilliseconds - t0;
            bool clockOk = Math.Abs(c - target) <= 1.01;
            double tPrevBg = -1, tPrevSub = -1, tOutBg = -1, tOutSub = -1;
            var sw = Stopwatch.StartNew();
            bool settled = false; int samples = 0; var note = new List<string>();
            var trace = new StringBuilder();
            while (sw.ElapsedMilliseconds < timeout) {
                Frames f = Sample();
                double ms = sw.ElapsedMilliseconds;
                trace.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5}", target, ms, f.PrevBg, f.PrevSub, f.OutBg, f.OutSub));
                samples++;
                if (tPrevBg < 0 && f.PrevBg >= 0 && Math.Abs(f.PrevBg - tf) <= 2) tPrevBg = ms;
                if (tPrevSub < 0 && f.PrevSub >= 0 && Math.Abs(f.PrevSub - tf) <= 2) tPrevSub = ms;
                if (tOutBg < 0 && f.OutBg >= 0 && Math.Abs(f.OutBg - tf) <= 2) tOutBg = ms;
                if (tOutSub < 0 && f.OutSub >= 0 && Math.Abs(f.OutSub - tf) <= 2) tOutSub = ms;
                bool subs = isNewUI ? (tPrevBg >= 0 && tPrevSub >= 0 && tOutBg >= 0 && tOutSub >= 0) : (tOutBg >= 0 && tOutSub >= 0);
                if (subs) break;
                Thread.Sleep(25);
            }
            traceAll.Append(trace);
            double allMs = Math.Max(Math.Max(tPrevBg, tPrevSub), Math.Max(tOutBg, tOutSub));
            if (isNewUI ? (tPrevBg >= 0 && tPrevSub >= 0 && tOutBg >= 0 && tOutSub >= 0) : (tOutBg >= 0 && tOutSub >= 0)) {
                // Verificar estabilidad durante 500 ms.
                settled = true;
                var st = Stopwatch.StartNew();
                while (st.ElapsedMilliseconds < 500) {
                    Frames f = Sample();
                    bool ok = Math.Abs(f.PrevBg - tf) <= 2 && Math.Abs(f.PrevSub - tf) <= 2 && Math.Abs(f.OutBg - tf) <= 2 && Math.Abs(f.OutSub - tf) <= 2;
                    if (!ok) { settled = false; note.Add("inestable_en_" + st.ElapsedMilliseconds + "ms"); }
                    Thread.Sleep(25);
                }
            } else note.Add("timeout");
            if (!clockOk) note.Add("reloj=" + c.ToString(CultureInfo.InvariantCulture));
            string line = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4:F1},{5:F1},{6:F1},{7:F1},{8:F1},{9:F1},{10:F1},{11},{12}",
                label, isNewUI ? "prev+out" : "out=preview_misma_ventana", target, tf, tClockMs, setCallMs,
                tPrevBg, tPrevSub, tOutBg, tOutSub, allMs, settled ? "si" : "no", string.Join(";", note));
            File.AppendAllText(csv, line + "\n", new UTF8Encoding(false));
            Log(line);
            Thread.Sleep(250);
        }
        File.WriteAllText(tracePath, traceAll.ToString(), new UTF8Encoding(false));
        // Pasada separada de reloj con sondeo UIA hasta confirmar el segundo objetivo.
        string clockCsv = Path.Combine(work, "reloj-" + label + ".csv");
        File.WriteAllText(clockCsv, "label,objetivo_s,setvalue_ms,reloj_confirmado_ms,reloj_leido_s\n", new UTF8Encoding(false));
        foreach (double target in targets) {
            double callMs;
            var sw = Stopwatch.StartNew();
            if (!SetSlider(target, out callMs)) break;
            double seen = -1; double confirm = -1;
            while (sw.ElapsedMilliseconds < 2500) {
                double c = ReadClockSeconds();
                if (Math.Abs(c - target) <= 1.01) { seen = c; confirm = sw.ElapsedMilliseconds; break; }
                Thread.Sleep(10);
            }
            string line = string.Format(CultureInfo.InvariantCulture, "{0},{1:F1},{2:F1},{3:F1},{4:F1}", label, target, callMs, confirm, seen);
            File.AppendAllText(clockCsv, line + "\n", new UTF8Encoding(false));
            Log("reloj " + line);
            Thread.Sleep(150);
        }
        return 0;
    }

    static void SavePng(Shot shot, string path) {
        if (shot == null) return;
        using (var bmp = new Bitmap(shot.W, shot.H, PixelFormat.Format24bppRgb)) {
            var d = bmp.LockBits(new Rectangle(0, 0, shot.W, shot.H), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            for (int y = 0; y < shot.H; y++) Marshal.Copy(shot.Data, y * shot.Stride, new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), shot.W * 3);
            bmp.UnlockBits(d);
            bmp.Save(path, ImageFormat.Png);
        }
    }
    static bool SeekSettle(double target, double fps, int timeoutMs, bool saveShot, string shotPath, out double allMs, out Frames stable) {
        allMs = -1; stable = new Frames();
        int tf = (int)Math.Round(target * fps);
        double callMs;
        if (!SetSlider(target, out callMs)) return false;
        var sw = Stopwatch.StartNew();
        bool ok = false;
        while (sw.ElapsedMilliseconds < timeoutMs) {
            Frames f = Sample();
            bool hit = Math.Abs(f.OutBg - tf) <= 2 && Math.Abs(f.OutSub - tf) <= 2 && Math.Abs(f.PrevBg - tf) <= 2 && Math.Abs(f.PrevSub - tf) <= 2;
            if (hit) {
                ok = true;
                var st = Stopwatch.StartNew();
                while (st.ElapsedMilliseconds < 600) {
                    Frames g = Sample();
                    if (Math.Abs(g.OutBg - tf) > 2 || Math.Abs(g.OutSub - tf) > 2 || Math.Abs(g.PrevBg - tf) > 2 || Math.Abs(g.PrevSub - tf) > 2) { ok = false; break; }
                    allMs = sw.ElapsedMilliseconds;
                    stable = g;
                    Thread.Sleep(30);
                }
                if (ok) break;
            }
            Thread.Sleep(25);
        }
        if (ok && saveShot) SavePng(Capture(hMain), shotPath);
        return ok;
    }
    static int DoLong(string label, string work) {
        int durationS = int.Parse(O("duration_s", "2730"));
        int endHoldS = int.Parse(O("end_hold_s", "5"));
        double fps = 30.0;
        string[] cps = O("checkpoints", "0,600,1200,1800,2400").Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
        string csv = Path.Combine(work, "ensayo-" + label + ".csv");
        File.WriteAllText(csv, "seccion,objetivo_s,tiempo_s_objetivo,tiempo_reloj_s,prev_fondo,prev_sub,out_fondo,out_sub,desv_entre_canales_cuadros,working_set_mb,private_mb,cpu_s,ok,notas\n", new UTF8Encoding(false));
        var swAll = Stopwatch.StartNew();
        Invoke("Reproducir");
        Log("reproduccion iniciada");
        long lastRes = -1;
        var cpDone = new HashSet<string>();
        bool failed = false;
        while (swAll.Elapsed < TimeSpan.FromSeconds(durationS)) {
            double t = swAll.Elapsed.TotalSeconds;
            if (lastRes < 0 || t - lastRes >= 20) {
                lastRes = (long)t;
                app.Refresh();
                string row = string.Format(CultureInfo.InvariantCulture, "recursos,0,{0:F1},{1:F1},-1,-1,-1,-1,-1,{2:F1},{3:F1},{4:F1},si,", t, ReadClockSeconds(), app.WorkingSet64 / 1048576.0, app.PrivateMemorySize64 / 1048576.0, app.TotalProcessorTime.TotalSeconds);
                File.AppendAllText(csv, row + "\n", new UTF8Encoding(false));
            }
            foreach (string cp in cps) {
                if (cpDone.Contains(cp)) continue;
                double ct = double.Parse(cp, CultureInfo.InvariantCulture) * 60.0;
                if (t >= ct) {
                    cpDone.Add(cp);
                    int tf = (int)Math.Round(ct * fps);
                    Frames f = Sample();
                    double c = ReadClockSeconds();
                    int dOut = Math.Abs(f.OutBg - f.OutSub);
                    int dPrev = Math.Abs(f.PrevBg - f.PrevSub);
                    bool ok = Math.Abs(f.OutBg - tf) <= 45 && Math.Abs(f.OutSub - tf) <= 45 && Math.Abs(f.PrevBg - tf) <= 45 && Math.Abs(f.PrevSub - tf) <= 45 && dOut <= 1 && dPrev <= 1;
                    if (!ok) failed = true;
                    app.Refresh();
                    string row = string.Format(CultureInfo.InvariantCulture, "checkpoint,{0:F0},{1:F1},{2:F1},{3},{4},{5},{6},{7},{8:F1},{9:F1},{10:F1},{11},",
                        ct, t, c, f.PrevBg, f.PrevSub, f.OutBg, f.OutSub, Math.Max(dOut, dPrev), app.WorkingSet64 / 1048576.0, app.PrivateMemorySize64 / 1048576.0, app.TotalProcessorTime.TotalSeconds, ok ? "si" : "no");
                    File.AppendAllText(csv, row + "\n", new UTF8Encoding(false));
                    SavePng(Capture(hMain), Path.Combine(work, "cp-" + label + "-" + cp + ".png"));
                    Log("checkpoint " + cp + " min " + row);
                }
            }
            Thread.Sleep(250);
        }
        // Si falta algun checkpoint (interrupcion o salida temprana), declarar incompleta, no PASS.
        foreach (string cp in cps) {
            if (!cpDone.Contains(cp)) {
                failed = true;
                Log("INCOMPLETA: falto checkpoint " + cp + " min.");
                string row = string.Format(CultureInfo.InvariantCulture, "incompleto,0,{0},0,-1,-1,-1,-1,-1,,,{1},faltan-checkpoints", cp, "no");
                try { File.AppendAllText(csv, row + "\n", new UTF8Encoding(false)); } catch { }
            }
        }
        // Cambio final: pausa, 35:00 -> 34:00, +1 min, Inicio, Negro y comprobaciones.
        Invoke("Pausar"); Thread.Sleep(350);
        double jf = double.Parse(O("jump_from", "2100"), CultureInfo.InvariantCulture);
        double jt = double.Parse(O("jump_to", "2040"), CultureInfo.InvariantCulture);
        double[] seeks = { jf, jt, jt + 60, 0 };
        string[] names = { "pausa_en_35", "salto_35_a_34", "salto_a_35", "inicio" };
        for (int i = 0; i < seeks.Length; i++) {
            double dummySet; SetSlider(seeks[i], out dummySet); Thread.Sleep(250);
            double allMs = 0; Frames fs = new Frames();
            double target = i == 0 ? seeks[i] : seeks[i];
            // Para el primer punto solo fijar posicion; los demas medir convergencia.
            bool ok = i == 0 ? true : SeekSettle(seeks[i], fps, 8000, true, Path.Combine(work, "final-" + label + "-" + names[i] + ".png"), out allMs, out fs);
            if (i == 0) { fs = Sample(); allMs = 0; }
            if (i > 0 && !ok) failed = true;
            string row = string.Format(CultureInfo.InvariantCulture, "final,{0:F1},{1:F1},{2:F1},{3},{4},{5},{6},{7:F1},,,{8},",
                seeks[i], seeks[i], allMs / 1000.0, fs.PrevBg, fs.PrevSub, fs.OutBg, fs.OutSub, i == 0 ? -1.0 : Math.Abs(fs.OutBg - fs.OutSub), ok ? "si" : "no");
            File.AppendAllText(csv, row + "\n", new UTF8Encoding(false));
            Log("final " + names[i] + " " + row);
        }
        // Negro y regreso.
        if (!Invoke("Negro")) failed = true;
        Thread.Sleep(600);
        SavePng(Capture(hMain), Path.Combine(work, "final-" + label + "-negro.png"));
        string nrow = string.Format(CultureInfo.InvariantCulture, "final,0,0,{0:F1},-1,-1,-1,-1,-1,,,si,negro", ReadClockSeconds());
        File.AppendAllText(csv, nrow + "\n", new UTF8Encoding(false));
        Invoke("Quitar negro"); Thread.Sleep(250);
        // Cierre y liberacion.
        app.Refresh();
        double memBefore = app.WorkingSet64 / 1048576.0;
        PostMessage(hMain, 0x0010, IntPtr.Zero, IntPtr.Zero);
        bool exited = app.WaitForExit(8000);
        if (!exited) { app.Kill(); app.WaitForExit(3000); }
        bool alive = false; try { Process.GetProcessById(app.Id); alive = true; } catch { }
        string crow = string.Format(CultureInfo.InvariantCulture, "cierre,0,0,0,-1,-1,-1,-1,-1,{0:F1},,,{1},proceso_vivo={2},duracion_total_s={3:F1}", memBefore, exited && !alive ? "si" : "no", alive, swAll.Elapsed.TotalSeconds);
        File.AppendAllText(csv, crow + "\n", new UTF8Encoding(false));
        Log(crow);
        return failed ? 5 : 0;
    }
}
