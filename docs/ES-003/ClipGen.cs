using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

// Generador local de clips ficticios 1080p30 para ES-003.
// Uso: ClipGen.exe <salida.mp4> <segundos> <fondo|subtitulos> <ffmpeg.exe> [kbps]
class ClipGen {
    const int W = 1920, H = 1080, FPS = 30;
    static void Main(string[] args) {
        if (args.Length < 4) {
            Console.Error.WriteLine("Uso: ClipGen.exe salida.mp4 segundos fondo|subtitulos ffmpeg.exe [kbps]");
            Environment.Exit(2);
        }
        string outPath = Path.GetFullPath(args[0]);
        double duration = double.Parse(args[1], CultureInfo.InvariantCulture);
        string style = args[2].ToLowerInvariant();
        string ffmpeg = args[3];
        int kbps = args.Length > 4 ? int.Parse(args[4], CultureInfo.InvariantCulture) : 1200;
        int total = (int)Math.Round(duration * FPS);
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));
        string ffArgs = "-hide_banner -loglevel error -y -f rawvideo -pix_fmt bgr24 -s " + W + "x" + H +
            " -r " + FPS + " -i - -f lavfi -i anullsrc=channel_layout=stereo:sample_rate=48000 -t " +
            duration.ToString("0.###", CultureInfo.InvariantCulture) +
            " -c:v h264_mf -b:v " + kbps + "k -pix_fmt yuv420p -g " + FPS +
            " -c:a aac -b:a 64k -movflags +faststart \"" + outPath + "\"";
        var psi = new ProcessStartInfo(ffmpeg, ffArgs) {
            UseShellExecute = false, RedirectStandardInput = true, RedirectStandardError = true,
            CreateNoWindow = true
        };
        bool fondo = style == "fondo";
        Color bg = fondo ? Color.FromArgb(14, 30, 44) : Color.FromArgb(26, 20, 48);
        Color accent = fondo ? Color.FromArgb(242, 182, 94) : Color.FromArgb(179, 166, 255);
        Color band = fondo ? Color.FromArgb(38, 78, 112) : Color.FromArgb(76, 56, 130);
        Color band2 = fondo ? Color.FromArgb(24, 52, 76) : Color.FromArgb(48, 38, 86);
        Color marker = fondo ? Color.FromArgb(0, 255, 0) : Color.FromArgb(255, 0, 255);
        string title = fondo ? "FONDO · PRUEBA 45 MIN" : "SUBTÍTULOS · PRUEBA 45 MIN";
        string subtitle = fondo ? "clip ficticio silencioso · 1080p30" : "laterales 1 y 2 · clip ficticio 1080p30";
        using (var p = Process.Start(psi)) {
            var errTask = p.StandardError.ReadToEndAsync();
            Stream stdin = p.StandardInput.BaseStream;
            using (var bmp = new Bitmap(W, H, PixelFormat.Format24bppRgb))
            using (var g = Graphics.FromImage(bmp)) {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using (var bBg = new SolidBrush(bg))
                using (var bAccent = new SolidBrush(accent))
                using (var bBand = new SolidBrush(band))
                using (var bBand2 = new SolidBrush(band2))
                using (var bWhite = new SolidBrush(Color.White))
                using (var bBlack = new SolidBrush(Color.Black))
                using (var bMarker = new SolidBrush(marker))
                using (var fTitle = new Font("Consolas", 88f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var fSub = new Font("Consolas", 44f, FontStyle.Regular, GraphicsUnit.Pixel))
                using (var fTime = new Font("Consolas", 220f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var fFrame = new Font("Consolas", 76f, FontStyle.Bold, GraphicsUnit.Pixel)) {
                    var sw = Stopwatch.StartNew();
                    var raw = new byte[W * H * 3];
                    for (int frame = 0; frame < total; frame++) {
                        g.FillRectangle(bBg, 0, 0, W, H);
                        if (fondo) {
                            int x1 = (int)((frame * 13L) % (W + 320)) - 320;
                            g.FillRectangle(bBand, x1, 180, 220, 620);
                            int x2 = W - ((int)((frame * 5L) % (W + 200)) - 100);
                            g.FillRectangle(bBand2, x2, 0, 140, H);
                            int cx = 120 + (int)((frame * 9L) % (W - 240));
                            g.FillEllipse(bAccent, cx - 46, 840, 92, 92);
                        } else {
                            int y1 = (int)((frame * 9L) % (H + 320)) - 320;
                            g.FillRectangle(bBand, 360, y1, 1200, 190);
                            int y2 = H - ((int)((frame * 6L) % (H + 260)) - 130);
                            g.FillRectangle(bBand2, 0, y2, W, 110);
                            int cx = W - 160 - (int)((frame * 7L) % (W - 320));
                            g.FillRectangle(bAccent, cx - 54, 840, 108, 108);
                        }
                        string t = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}",
                            (frame / FPS) / 60, (frame / FPS) % 60);
                        g.DrawString(title, fTitle, bAccent, 70, 52);
                        g.DrawString(subtitle, fSub, bWhite, 76, 158);
                        g.DrawString(t, fTime, bWhite, 76, 300);
                        g.DrawString("frame " + frame.ToString("000000", CultureInfo.InvariantCulture) + " / " + total.ToString("000000", CultureInfo.InvariantCulture),
                            fFrame, bAccent, 80, 600);
                        // Código de barras: 20 bits del número de cuadro, LSB a la izquierda, tira inferior.
                        for (int bit = 0; bit < 20; bit++) {
                            bool one = ((frame >> bit) & 1) != 0;
                            g.FillRectangle(one ? bWhite : bBlack, bit * 96, 980, 96, 80);
                        }
                        // Marco de marcador para localizar el video en capturas.
                        g.FillRectangle(bMarker, 0, 0, W, 24);
                        g.FillRectangle(bMarker, 0, 0, 24, H);
                        g.FillRectangle(bMarker, W - 24, 0, 24, H);
                        g.FillRectangle(bMarker, 0, H - 12, W, 12);
                        var data = bmp.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                        try {
                            for (int y = 0; y < H; y++) Marshal.Copy(new IntPtr(data.Scan0.ToInt64() + (long)y * data.Stride), raw, y * W * 3, W * 3);
                        } finally { bmp.UnlockBits(data); }
                        stdin.Write(raw, 0, raw.Length);
                        if (frame % 300 == 0) {
                            Console.Error.WriteLine("{0}: {1}/{2} ({3:F1} s)", style, frame, total, sw.Elapsed.TotalSeconds);
                        }
                    }
                    stdin.Close();
                    p.WaitForExit();
                    string err = errTask.Result;
                    if (!string.IsNullOrEmpty(err)) Console.Error.WriteLine(err);
                    if (p.ExitCode != 0) { Console.Error.WriteLine("ffmpeg exit " + p.ExitCode); Environment.Exit(1); }
                    Console.WriteLine(style + " ok frames=" + total + " elapsed=" + sw.Elapsed.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture) + "s size=" + new FileInfo(outPath).Length);
                }
            }
        }
    }
}
