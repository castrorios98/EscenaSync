using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Automation;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Xml.Linq;
using Forms = System.Windows.Forms;

static class Program {
    [STAThread] static void Main() {
        var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
        app.Run(new Panel());
    }
}

sealed class Output : Window {
    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y,
        int width, int height, uint flags);
    readonly Image picture = new Image { Stretch = Stretch.Uniform };
    readonly Border black = new Border { Background = Brushes.Black };
    public Output(ImageSource image, string title, bool preview) {
        Title = title;
        Background = Brushes.Black;
        ShowActivated = false;
        ShowInTaskbar = preview;
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        Width = 480; Height = 300;
        picture.Source = image;
        var content = new Grid();
        content.Children.Add(picture);
        content.Children.Add(black);
        Content = content;
        AutomationProperties.SetName(this, title);
        SetBlack(true);
    }
    public void SetBlack(bool on) {
        black.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
    }
    public void Place(Forms.Screen s) {
        var b = s.Bounds;
        if (!SetWindowPos(new WindowInteropHelper(this).Handle, new IntPtr(-1),
                b.X, b.Y, b.Width, b.Height, 0x0010))
            throw new InvalidOperationException("No se pudo abrir la pantalla " + s.DeviceName + ".");
    }
}
sealed partial class Panel : Window {
    readonly TextBox background = new TextBox(), subtitles = new TextBox();
    readonly ComboBox center = new ComboBox(), side1 = new ComboBox(), side2 = new ComboBox();
    readonly CheckBox mute = new CheckBox { Content = "Silenciar audio del fondo" };
    readonly Slider seek = new Slider { Minimum = 0, Maximum = 1, IsMoveToPointEnabled = true };
    readonly TextBlock status = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 16, 0, 0) };
    readonly TextBlock position = new TextBlock();
    readonly DispatcherTimer ticker = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
    Button play, pause, black, back, forward, restart;
    readonly List<Output> outputs = new List<Output>();
    Forms.Screen[] screens;
    ClockGroup clock;
    MediaPlayer bg, sub;
    VideoDrawing bgDrawing, subDrawing;
    DrawingImage mainImage, sideImage;
    double subtitlesDuration;
    bool bgReady, subReady, running, dragging, internalSeek, isBlack, atEnd, pendingSeek, closing;
    double duration, stablePosition, desiredPosition;
    DateTime loadDeadline, seekDeadline;
    int generation;
    string topology;
    string preparedTopology;
    static readonly string config = ResolveConfig();
    static string ResolveConfig() {
        string custom = Environment.GetEnvironmentVariable("ESCENASYNC_CONFIG");
        if (!string.IsNullOrWhiteSpace(custom)) return Path.GetFullPath(custom.Trim());
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EscenaSync", "montaje.xml");
    }

    public Panel() {
        Title = "EscenaSync · Control de escenario";
        Width = 1380; Height = 880; MinWidth = 1080; MinHeight = 640;
        Background = Theme.Canvas; Foreground = Theme.Text;
        FontFamily = Theme.FontUi; FontSize = 14;
        UseLayoutRounding = true; SnapsToDevicePixels = true;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        BuildInterface();
        mute.Checked += delegate { if (bg != null) bg.IsMuted = true; };
        mute.Unchecked += delegate { if (bg != null) bg.IsMuted = false; };
        seek.AddHandler(Thumb.DragStartedEvent, new DragStartedEventHandler(delegate { dragging = true; }));
        seek.AddHandler(Thumb.DragCompletedEvent, new DragCompletedEventHandler(delegate {
            dragging = false; Jump(seek.Value);
        }));
        seek.ValueChanged += delegate {
            if (!internalSeek && !dragging && Ready) Jump(seek.Value);
            else if (dragging) UpdatePosition(seek.Value);
        };
        PreviewKeyDown += delegate(object sender, KeyEventArgs e) {
            if (e.Key == Key.Escape && outputs.Count != 0) {
                e.Handled = true; Reset("Salidas cerradas con Escape.");
                SwitchToPreparation();
            }
        };
        center.SelectionChanged += SelectionChanged; side1.SelectionChanged += SelectionChanged; side2.SelectionChanged += SelectionChanged;
        background.TextChanged += SelectionChanged; subtitles.TextChanged += SelectionChanged;
        ticker.Tick += delegate { Tick(); };
        LoadScreens();
        status.Text = "Cargue los videos. Use «Ensayo en ventanas» si solo tiene una pantalla.";
        Restore();
        RefreshControls();
        UpdateVisualState();
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += DisplayChanged;
        Closed += delegate {
            closing = true;
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= DisplayChanged;
            Reset("");
        };
    }

    void SelectionChanged(object sender, RoutedEventArgs e) {
        if (clock != null) Reset("Cambió el montaje. Prepare nuevamente las salidas.");
        UpdateVisualState();
    }
    static string DisplayId(Forms.Screen s) { return s.DeviceName; }
    static string Signature(IEnumerable<Forms.Screen> items) {
        return string.Join("|", items.OrderBy(s => s.DeviceName).Select(s => string.Format(
            CultureInfo.InvariantCulture, "{0}:{1},{2},{3},{4}:{5}", s.DeviceName,
            s.Bounds.X, s.Bounds.Y, s.Bounds.Width, s.Bounds.Height, s.Primary)));
    }
    void LoadScreens() {
        screens = Forms.Screen.AllScreens.OrderBy(s => s.DeviceName).ToArray();
        topology = Signature(screens);
        foreach (var c in new[] { center, side1, side2 }) {
            c.Items.Clear(); c.Items.Add("(sin asignar)");
            for (int i = 0; i < screens.Length; i++)
                c.Items.Add(string.Format("{0} · {1} × {2}{3}", i + 1, screens[i].Bounds.Width,
                    screens[i].Bounds.Height, screens[i].Primary ? " · principal" : ""));
            c.SelectedIndex = 0;
        }
    }
    string SelectedId(ComboBox c) { return c.SelectedIndex > 0 ? DisplayId(screens[c.SelectedIndex - 1]) : ""; }
    void SelectId(ComboBox c, string value) {
        c.SelectedIndex = Array.FindIndex(screens, s => DisplayId(s) == value) + 1;
    }
    void DisplayChanged(object sender, EventArgs e) {
        if (closing) return;
        Dispatcher.BeginInvoke(new Action(delegate {
            if (closing || Signature(Forms.Screen.AllScreens) == topology) return;
            Fail(UiFailure.Disconnected, "Cambió la conexión de pantallas. Use «Identificar» y reasigne las salidas.");
            LoadScreens();
            UpdateVisualState();
        }));
    }
    void Identify() {
        if (clock != null) { status.Text = "Cierre las salidas antes de identificar pantallas."; return; }
        if (Signature(Forms.Screen.AllScreens) != topology) LoadScreens();
        var ids = new List<Window>();
        try {
            for (int i = 0; i < screens.Length; i++) {
                var output = new Output(null, "Identificar pantalla", false);
                output.Content = new Border { Background = new SolidColorBrush(Color.FromRgb(15, 36, 55)), Child =
                    new TextBlock { Text = "Pantalla " + (i + 1), FontSize = 64, Foreground = Brushes.White,
                        HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } };
                ids.Add(output);
                output.Show(); output.Place(screens[i]);
            }
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            timer.Tick += delegate { timer.Stop(); foreach (Window w in ids) w.Close(); };
            timer.Start();
        } catch (Exception ex) {
            foreach (Window w in ids) w.Close();
            status.Text = ex.Message;
        }
    }

    void Save() {
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(config));
            new XElement("montaje", new XAttribute("pantallas", topology),
                new XElement("fondo", background.Text), new XElement("subtitulos", subtitles.Text),
                new XElement("centro", SelectedId(center)), new XElement("lateral1", SelectedId(side1)),
                new XElement("lateral2", SelectedId(side2)), new XElement("silencio", mute.IsChecked == true)).Save(config);
            status.Text = "Montaje guardado en esta PC.";
            UpdateVisualState();
        } catch (Exception ex) { status.Text = "No se pudo guardar: " + ex.Message; UpdateVisualState(); }
    }
    void Restore() {
        if (!File.Exists(config)) return;
        try {
            var x = XElement.Load(config);
            background.Text = (string)x.Element("fondo") ?? ""; subtitles.Text = (string)x.Element("subtitulos") ?? "";
            mute.IsChecked = (bool?)x.Element("silencio") ?? false;
            if ((string)x.Attribute("pantallas") != topology) {
                status.Text = "Se recuperaron los videos. La conexión de pantallas cambió: identifíquelas y elíjalas otra vez.";
                return;
            }
            SelectId(center, (string)x.Element("centro")); SelectId(side1, (string)x.Element("lateral1"));
            SelectId(side2, (string)x.Element("lateral2"));
            status.Text = "Montaje recuperado. Compruebe las salidas si cambió el cableado.";
        } catch { status.Text = "No se pudo leer el montaje guardado; puede configurarlo otra vez."; }
    }
    static string LocalVideo(string input, string title) {
        var p = input.Trim();
        if (p.Length < 3 || !char.IsLetter(p[0]) || p[1] != ':' || p[2] != '\\' ||
                !Path.GetExtension(p).Equals(".mp4", StringComparison.OrdinalIgnoreCase) || !File.Exists(p))
            throw new InvalidOperationException("Elija un archivo MP4 local para " + title + ".");
        return Path.GetFullPath(p);
    }
    void Prepare(bool preview) {
        Reset("");
        try {
            if (Signature(Forms.Screen.AllScreens) != topology) {
                LoadScreens();
                if (!preview) throw new InvalidOperationException("Cambió la conexión. Identifique las pantallas y vuelva a elegirlas.");
            }
            var a = LocalVideo(background.Text, "los fondos");
            var b = LocalVideo(subtitles.Text, "los subtítulos");
            var indexes = new[] { center.SelectedIndex, side1.SelectedIndex, side2.SelectedIndex };
            if (!preview && (indexes[0] <= 0 || indexes[1] <= 0 || indexes.Where(i => i > 0).Distinct().Count() != indexes.Count(i => i > 0)))
                throw new InvalidOperationException("Elija una pantalla para el centro y otra distinta para el lateral. Si usa dos laterales directos, elija también la tercera.");
            if (!preview && indexes.Where(i => i > 0).Any(i => screens[i - 1].Primary))
                throw new InvalidOperationException("Deje la pantalla principal libre para el panel de control. Para una sola pantalla, use «Ensayo en ventanas».");
            var pair = new ParallelTimeline { FillBehavior = FillBehavior.HoldEnd };
            pair.Children.Add(new MediaTimeline(new Uri(a)) { FillBehavior = FillBehavior.HoldEnd });
            pair.Children.Add(new MediaTimeline(new Uri(b)) { FillBehavior = FillBehavior.Stop });
            clock = (ClockGroup)pair.CreateClock(true);
            clock.Controller.Begin();
            clock.Controller.Pause();
            int revision = generation;
            bg = MakePlayer((MediaClock)clock.Children[0], true, revision);
            sub = MakePlayer((MediaClock)clock.Children[1], false, revision);
            bgDrawing = new VideoDrawing { Player = bg, Rect = new Rect(0, 0, 1920, 1080) };
            subDrawing = new VideoDrawing { Player = sub, Rect = new Rect(0, 0, 1920, 1080) };
            mainImage = new DrawingImage(bgDrawing);
            sideImage = new DrawingImage(subDrawing);
            previewSession = preview;
            preparedTopology = preview ? null : topology;
            loadDeadline = DateTime.UtcNow.AddSeconds(15);
            status.Text = "Preparando ambos videos. Las salidas permanecerán en negro hasta reproducir.";
            for (int i = 0; i < (preview ? 2 : indexes[2] > 0 ? 3 : 2); i++) {
                var image = i == 0 ? mainImage : sideImage;
                var name = i == 0 ? "Fondos" : "Subtítulos";
                var w = new Output(image, name, preview);
                if (preview) {
                    w.WindowStartupLocation = WindowStartupLocation.Manual;
                    w.Owner = this;
                    w.Width = Math.Min(400, (ActualWidth - 54) / 2);
                    w.Height = 218;
                    double l = Left + 20 + i * (w.Width + 12);
                    double t = Top + 54;
                    var wa = Forms.Screen.PrimaryScreen.WorkingArea;
                    l = Math.Max(wa.Left, Math.Min(l, wa.Right - w.Width));
                    t = Math.Max(wa.Top, Math.Min(t, wa.Bottom - w.Height));
                    w.Left = l; w.Top = t;
                }
                outputs.Add(w);
                w.Closed += delegate {
                    if (revision == generation) Fail(UiFailure.OutputClosed, "Se cerró una salida; el montaje se detuvo.", w);
                };
                var destination = preview ? null : screens[indexes[i] - 1];
                if (destination != null) w.SourceInitialized += delegate { w.Place(destination); };
                w.Show();
                if (destination != null) w.Place(destination);
            }
            AttachPreviewSources();
            UpdateVisualState();
            ticker.Start();
        } catch (Exception ex) {
            string m = ex.Message ?? "";
            bool setup = m.IndexOf("pantalla", StringComparison.OrdinalIgnoreCase) >= 0 ||
                m.IndexOf("conexi", StringComparison.OrdinalIgnoreCase) >= 0;
            Fail(setup ? UiFailure.Setup : UiFailure.File, "No se pudo preparar: " + m);
        }
    }

    MediaPlayer MakePlayer(MediaClock media, bool main, int revision) {
        // Seek targets still come from the one root clock. Enable frame updates on
        // both players without resuming playback when the operator seeks in pause.
        var p = new MediaPlayer { IsMuted = !main || mute.IsChecked == true, ScrubbingEnabled = true };
        p.MediaOpened += delegate {
            if (revision != generation) return;
            if (!p.HasVideo || p.NaturalVideoWidth <= 0 || p.NaturalVideoHeight <= 0 || !p.NaturalDuration.HasTimeSpan) {
                Fail(UiFailure.File, "El archivo no tiene un video local reproducible. Pruebe MP4 H.264."); return;
            }
            Dispatcher.BeginInvoke(new Action(delegate {
                if (revision != generation) return;
                if (main) bgReady = true; else subReady = true;
                UpdateVisualState();
                if (bgReady && subReady) {
                    duration = bg.NaturalDuration.TimeSpan.TotalSeconds;
                    subtitlesDuration = sub.NaturalDuration.TimeSpan.TotalSeconds;
                    bgDrawing.Rect = new Rect(0, 0, bg.NaturalVideoWidth, bg.NaturalVideoHeight);
                    subDrawing.Rect = new Rect(0, 0, sub.NaturalVideoWidth, sub.NaturalVideoHeight);
                    if (duration <= 0 || subtitlesDuration <= 0) {
                        Fail(UiFailure.File, "Uno de los videos tiene una duración inválida."); return;
                    }
                    internalSeek = true; seek.Maximum = duration; internalSeek = false;
                    UpdatePosition(0);
                    status.Text = Math.Abs(duration - subtitlesDuration) < 0.25
                        ? "Ambos videos listos. Pulse «Reproducir ambos»."
                        : "Ambos listos, pero las duraciones no coinciden. Verifique la alineación durante el ensayo.";
                    RefreshControls();
                    UpdateVisualState();
                    OnMontageReady();
                }
            }));
        };
        p.MediaFailed += delegate(object sender, ExceptionEventArgs e) {
            if (revision == generation) Dispatcher.BeginInvoke(new Action(delegate {
                if (revision == generation) Fail(UiFailure.File, "Falló el video de " + (main ? "fondos" : "subtítulos") +
                    ". Revise el archivo o pruebe MP4 H.264.");
            }));
        };
        p.Clock = media;
        return p;
    }
    bool Ready { get { return clock != null && bgReady && subReady; } }
    double Current { get {
        if (pendingSeek) return desiredPosition;
        if (atEnd) return duration;
        return clock != null && clock.CurrentTime.HasValue ?
            Math.Min(duration, clock.CurrentTime.Value.TotalSeconds) : stablePosition;
    } }
    void Tick() {
        if (!Ready) {
            if (DateTime.UtcNow > loadDeadline) Fail(UiFailure.File, "Uno de los videos no quedó listo. Revise el formato y vuelva a preparar.");
            UpdateVisualState();
            return;
        }
        if (preparedTopology != null && Signature(Forms.Screen.AllScreens) != preparedTopology) {
            Fail(UiFailure.Disconnected, "Se desconectó una salida. Vuelva a identificar las pantallas.");
            LoadScreens(); return;
        }
        if (pendingSeek && (DateTime.UtcNow >= seekDeadline ||
            (clock.CurrentTime.HasValue && Math.Abs(clock.CurrentTime.Value.TotalSeconds - desiredPosition) < 0.15))) pendingSeek = false;
        stablePosition = Current;
        ApplyBlack();
        if (running && stablePosition >= duration - 0.04) {
            atEnd = true; running = false; clock.Controller.Pause(); SetBlack(true);
            status.Text = "Terminó el video de fondos.";
        }
        if (!dragging) {
            internalSeek = true; seek.Value = stablePosition; internalSeek = false;
            UpdatePosition(stablePosition);
        }
        UpdateVisualState();
    }
    static string Stamp(double seconds) {
        return TimeSpan.FromSeconds(Math.Max(0, seconds)).ToString(@"hh\:mm\:ss");
    }
    void UpdatePosition(double v) {
        position.Text = Stamp(v) + " / " + Stamp(duration);
        UpdateTimeText(v);
    }
    void Jump(double target) {
        if (!Ready) return;
        // Seek the root once; both media timelines inherit the same position.
        desiredPosition = Math.Max(0, Math.Min(target, Math.Max(0, duration - 0.001)));
        atEnd = false;
        pendingSeek = true; seekDeadline = DateTime.UtcNow.AddMilliseconds(400);
        clock.Controller.SeekAlignedToLastTick(TimeSpan.FromSeconds(desiredPosition), TimeSeekOrigin.BeginTime);
        internalSeek = true; seek.Value = desiredPosition; internalSeek = false;
        UpdatePosition(desiredPosition);
    }
    void Play() {
        if (!Ready) return;
        if (atEnd) Jump(0);
        clock.Controller.Resume(); running = true; SetBlack(false);
        status.Text = "Reproduciendo ambos videos.";
        UpdateVisualState();
    }
    void Pause() {
        if (!Ready) return;
        clock.Controller.Pause(); running = false;
        status.Text = "Ambos videos en pausa.";
        UpdateVisualState();
    }
    void ToggleBlack() { if (Ready) SetBlack(!isBlack); }
    void SetBlack(bool state) {
        isBlack = state;
        ApplyBlack();
        black.Content = state ? "Quitar negro" : "Negro";
        UpdateVisualState();
    }
    void ApplyBlack() {
        for (int i = 0; i < outputs.Count; i++)
            outputs[i].SetBlack(isBlack || (i > 0 && Current >= subtitlesDuration));
    }
    void RefreshControls() {
        play.IsEnabled = pause.IsEnabled = restart.IsEnabled = back.IsEnabled =
            forward.IsEnabled = black.IsEnabled = seek.IsEnabled = Ready;
    }
    void Reset(string message, Output alreadyClosing = null) {
        generation++; ticker.Stop();
        failure = pendingFailure; pendingFailure = UiFailure.None;
        if (failure == UiFailure.None) failureMessage = null;
        if (clock != null) clock.Controller.Remove();
        clock = null; preparedTopology = null;
        if (bg != null) { bg.Clock = null; bg.Close(); bg = null; }
        if (sub != null) { sub.Clock = null; sub.Close(); sub = null; }
        foreach (Output o in outputs.ToArray()) if (o != alreadyClosing) o.Close();
        outputs.Clear(); bgReady = subReady = running = dragging = atEnd = pendingSeek = false;
        duration = stablePosition = subtitlesDuration = 0;
        if (bgPreviewImage != null) bgPreviewImage.Source = null;
        if (subPreviewImage != null) subPreviewImage.Source = null;
        mainImage = sideImage = null;
        bgDrawing = subDrawing = null;
        previewSession = false;
        uiStarted = false;
        internalSeek = true; seek.Value = 0; seek.Maximum = 1; internalSeek = false;
        UpdatePosition(0); SetBlack(true); RefreshControls();
        status.Text = message;
        UpdateVisualState();
    }
}
