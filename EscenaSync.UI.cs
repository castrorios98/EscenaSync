using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using IoPath = System.IO.Path;
using Path = System.Windows.Shapes.Path;

sealed class CheckView {
    public Border IconBox;
    public Path Icon;
    public TextBlock Title;
    public TextBlock Detail;
}

sealed partial class Panel {
    enum UiFailure { None, File, Setup, Disconnected, OutputClosed }
    enum PanelMode { Preparation, Operation }

    UiFailure pendingFailure, failure;
    string failureMessage;
    bool previewSession, uiStarted, compact;
    PanelMode mode = PanelMode.Preparation;

    Grid rootGrid, prepMainGrid, opStageGrid, prepView, opView;
    bool uiReady;
    Border headerBar, prepFooter, previewsPanel, transportCard, opBand;
    StackPanel controlsPanel;
    Image brandLogo;
    Button prepModeBtn, opModeBtn, goPrepBtn, probarBtn, guardarBtn, prepararBtn, stopBtn, blackVisual;
    Path prepModeIcon, opModeIcon;
    TextBlock prepModeTitle, opModeTitle, prepModeSub, opModeSub;
    PillView prepPill, opPill;
    TextBlock prepStatusNote;
    ColumnDefinition previewColDef;
    TextBlock previewSubText, previewsTitle, bandAudioMeta;
    List<Border> prepCards = new List<Border>();

    // Preparación
    Border bgCard, subCard, rowCenter, rowSide1, rowSide2, prepAlert;
    TextBlock bgName, bgMeta, bgNote, subName, subMeta, subNote;
    Button bgChoose, subChoose, centerBtn, side1Btn, side2Btn;
    TextBlock centerMeta, side1Meta, side2Meta, prepAlertText;
    ChipView bgChip, subChip, centerChip, side1Chip, side2Chip, outputsSummaryChip;
    ToggleButton muteToggle;
    Popup screenPopup;
    StackPanel screenMenu;
    ComboBox screenPopupCombo;
    Border tileCenter, tileSide1, tileSide2;
    TextBlock tileFlagCenter, tileFlagSide1, tileFlagSide2;
    TextBlock tileStateCenter, tileStateSide1, tileStateSide2;
    CheckView chkFiles, chkScreens, chkDuration, chkBlack;
    TextBlock flowFiles, flowScreens, flowRun, prepSummary;
    Border flowDotFiles, flowDotScreens, flowDotRun;
    List<TextBlock> prepSecSubs = new List<TextBlock>();
    List<Button> prepFootButtons = new List<Button>();

    // Operación
    TextBlock bandTitle, bandMsg, timeHours, timeMain, timeClockSep, timeTotal, progCurrent, progEnd, hintText;
    ChipView chipBg, chipSub, pvBgChip, pvSubChip, outChipCenter, outChipSide1, outChipSide2;
    Border previewNote, pvBgCard, pvSubCard, pvBgScreen, pvSubScreen, pvBgFlag, pvSubFlag, pvBgEmpty, pvSubEmpty, pvBgLoading, pvSubLoading, pvSubEnded;
    Grid previewsHeadGrid;
    TextBlock pvBgEmptyTitle, pvBgEmptyText, pvSubEmptyTitle, pvSubEmptyText, previewNoteText;
    TextBlock pvBgFootSmall, pvSubFootSmall;
    Image bgPreviewImage, subPreviewImage;
    TextBlock outMetaCenter, outMetaSide1, outMetaSide2;
    Border outAccentCenter, outAccentSide1, outAccentSide2, outCardCenter, outCardSide1, outCardSide2;

    static readonly string IconPlay = "M7 4 L20 12 L7 20 Z";
    static readonly string IconPause = "M6 4 H10 V20 H6 Z M14 4 H18 V20 H14 Z";
    static readonly string IconStop = "M5 5 H19 V19 H5 Z";
    static readonly string IconBack = "M11 6 L5 12 L11 18 M18 6 L12 12 L18 18";
    static readonly string IconForward = "M13 6 L19 12 L13 18 M6 6 L12 12 L6 18";
    static readonly string IconRestart = "M4 5 V10 H9 M5 10 A7.5 7.5 0 1 1 7 18";
    static readonly string IconEyeOff = "M3 3 L21 21 M10.6 5.2 C11 5.1 11.5 5 12 5 C17.5 5 21 12 21 12 C20.2 13.4 19.1 14.8 17.8 16 M6.5 7.2 C4.6 8.7 3 12 3 12 C3 12 6.5 19 12 19 C14.2 19 16.1 18.1 17.6 17";
    static readonly string IconEye = "M3 12 C3 12 6.5 5 12 5 C17.5 5 21 12 21 12 C21 12 17.5 19 12 19 C6.5 19 3 12 3 12 Z M12 9.5 A2.5 2.5 0 1 1 11.99 9.5";
    static readonly string IconWarning = "M12 3 L21 20 H3 Z M12 9 V14 M12 17 V17.2";
    static readonly string IconCheck = "M4 12 L9 17 L20 6";
    static readonly string IconFilm = "M3 4 H21 V20 H3 Z M3 9 H21 M3 15 H21 M8 4 V20 M16 4 V20";
    static readonly string IconSubs = "M3 5 H21 V19 H3 Z M7 15 H11 M13 15 H17 M7 10 H13";
    static readonly string IconSpeaker = "M4 9 V15 H8 L13 19 V5 L8 9 H4 Z M16.5 8.5 C18 10 18 14 16.5 15.5 M19 6 C22 9 22 15 19 18";
    static readonly string IconSave = "M5 4 H16 L19 7 V20 H5 Z M8 4 V10 H16 V4 M8 20 V14 H16 V20";
    static readonly string IconMonitor = "M3 4 H21 V16 H3 Z M8 20 H16 M12 16 V20";
    static readonly string IconPreviewWin = "M3 5 H21 V17 H3 Z M9 9.5 L14 11.5 L9 13.5 Z M8 20 H16";
    static readonly string IconSettings = "M4 7 H20 M4 12 H20 M4 17 H20 M8 5 V9 M16 10 V14 M11 15 V19";
    static readonly string IconCalib = "M4 20 V4 H20 V20 Z M4 9 H20 M9 4 V20";
    static readonly string IconChevron = "M6 9 L12 15 L18 9";
    static readonly string IconLock = "M6 11 H18 V20 H6 Z M8 11 V8 C8 5.8 9.8 4 12 4 C14.2 4 16 5.8 16 8 V11";
    static readonly string IconArrow = "M5 12 H19 M13 6 L19 12 L13 18";

    static ImageSource LoadBrandLogo() {
        try {
            var asm = Assembly.GetExecutingAssembly();
            using (var s = asm.GetManifestResourceStream("PrismaLogo.png")) {
                if (s == null) return null;
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = s;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
        } catch { return null; }
    }

    void BuildInterface() {
        uiReady = true;
        double workW = SystemParameters.WorkArea.Width;
        double workH = SystemParameters.WorkArea.Height;
        Width = Math.Min(1380, Math.Max(1080, workW - 20));
        Height = Math.Min(880, Math.Max(640, workH - 20));
        MinWidth = 1060; MinHeight = 620;
        Background = Theme.Canvas;
        Foreground = Theme.Text;
        UseLayoutRounding = true; SnapsToDevicePixels = true;

        rootGrid = new Grid();
        rootGrid.Background = Theme.Canvas;
        rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        rootGrid.Children.Add(BuildHeader());

        prepView = BuildPreparationView();
        Grid.SetRow(prepView, 1);
        rootGrid.Children.Add(prepView);

        opView = BuildOperationView();
        Grid.SetRow(opView, 1);
        opView.Visibility = Visibility.Collapsed;
        rootGrid.Children.Add(opView);

        Content = rootGrid;
        SizeChanged += delegate { ApplyLayout(); };
        ApplyLayout();
        UpdateModeTabs();
    }

    Border BuildHeader() {
        headerBar = new Border {
            Background = Theme.Canvas, BorderBrush = Theme.Line, BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(24, 0, 24, 0), Height = 72
        };
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(246) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        // Marca con logo oficial derivado fiel
        var brand = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        brandLogo = new Image {
            Width = 44, Height = 44, Stretch = Stretch.Uniform, SnapsToDevicePixels = true
        };
        RenderOptions.SetBitmapScalingMode(brandLogo, BitmapScalingMode.HighQuality);
        brandLogo.Source = LoadBrandLogo();
        brandLogo.Margin = new Thickness(0, 0, 12, 0);
        brand.Children.Add(brandLogo);
        var brandCopy = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        var kicker = Theme.Txt("PRISMA", 9.5, Theme.Amber, Theme.FontDisplay, FontWeights.SemiBold);
        var name = new TextBlock { FontFamily = Theme.FontDisplay, FontSize = 21, FontWeight = FontWeights.SemiBold };
        var n1 = new Run("Escena"); var n2 = new Run("Sync") { Foreground = Theme.Aqua };
        name.Inlines.Add(n1); name.Inlines.Add(n2);
        brandCopy.Children.Add(kicker); brandCopy.Children.Add(name);
        brand.Children.Add(brandCopy);
        grid.Children.Add(brand);

        // Selector de modo
        var modes = new Border {
            Background = Theme.Frozen(8, 12, 17), BorderBrush = Theme.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(14), Padding = new Thickness(4), HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        var modeStack = new StackPanel { Orientation = Orientation.Horizontal };
        prepModeBtn = BuildModeButton(true, IconSettings, "Preparación", "Videos, pantallas y ensayo", out prepModeIcon, out prepModeTitle, out prepModeSub);
        opModeBtn = BuildModeButton(false, IconMonitor, "Operación en vivo", "Contador, transporte y salidas", out opModeIcon, out opModeTitle, out opModeSub);
        prepModeBtn.Click += delegate { SwitchToPreparation(); };
        opModeBtn.Click += delegate { SwitchToOperation(); };
        modeStack.Children.Add(prepModeBtn);
        modeStack.Children.Add(opModeBtn);
        modes.Child = modeStack;
        grid.Children.Add(modes); Grid.SetColumn(modes, 1);

        // Estado actual y versión
        var statusStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
        prepPill = new PillView(); prepPill.Aqua("Montaje preparado");
        opPill = new PillView(); opPill.Muted("Sin archivos");
        statusStack.Children.Add(prepPill.Box);
        statusStack.Children.Add(opPill.Box);
        var ver = Theme.Mono("Prototipo 0.2 · ES-002 · sin datos reales", 9.5, Theme.Muted);
        ver.Margin = new Thickness(0, 4, 0, 0);
        statusStack.Children.Add(ver);
        grid.Children.Add(statusStack); Grid.SetColumn(statusStack, 2);

        headerBar.Child = grid;
        return headerBar;
    }

    Button BuildModeButton(bool prep, string iconData, string title, string sub, out Path icon, out TextBlock titleText, out TextBlock subText) {
        var b = new Button {
            Background = Theme.Transparent, BorderBrush = Theme.Transparent, BorderThickness = new Thickness(1),
            Padding = new Thickness(9, 6, 14, 6), MinHeight = 46, Cursor = Cursors.Hand,
            Template = Theme.ButtonTemplate(Theme.Surface2, 10)
        };
        AutomationProperties.SetName(b, title);
        var sp = new StackPanel { Orientation = Orientation.Horizontal };
        var icBox = new Border {
            Width = 30, Height = 30, CornerRadius = new CornerRadius(8), Background = Theme.Surface2,
            BorderBrush = Theme.Line, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 9, 0)
        };
        icon = Theme.Icon(iconData, 16, Theme.Muted);
        icon.HorizontalAlignment = HorizontalAlignment.Center; icon.VerticalAlignment = VerticalAlignment.Center;
        icBox.Child = icon;
        sp.Children.Add(icBox);
        var copy = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        titleText = Theme.Txt(title, 13, Theme.Text2, Theme.FontUi, FontWeights.SemiBold);
        subText = Theme.Txt(sub, 10.5, Theme.Muted);
        copy.Children.Add(titleText); copy.Children.Add(subText);
        sp.Children.Add(copy);
        b.Content = sp;
        b.Tag = prep ? "prep" : "op";
        return b;
    }

    void UpdateModeTabs() {
        if (prepModeBtn == null) return;
        bool prep = mode == PanelMode.Preparation;
        StyleModeTab(prepModeBtn, prepModeIcon, prepModeTitle, prepModeSub, prep);
        StyleModeTab(opModeBtn, opModeIcon, opModeTitle, opModeSub, !prep);
        if (prepView != null) prepView.Visibility = prep ? Visibility.Visible : Visibility.Collapsed;
        if (opView != null) opView.Visibility = prep ? Visibility.Collapsed : Visibility.Visible;
        if (prepPill != null) prepPill.Box.Visibility = prep ? Visibility.Visible : Visibility.Collapsed;
        if (opPill != null) opPill.Box.Visibility = prep ? Visibility.Collapsed : Visibility.Visible;
    }
    void StyleModeTab(Button b, Path icon, TextBlock title, TextBlock sub, bool active) {
        if (active) {
            b.Background = Theme.Surface2; b.BorderBrush = Theme.Frozen(52, 73, 93);
            b.Opacity = 1; icon.Stroke = Theme.Aqua; title.Foreground = Theme.White; sub.Foreground = Theme.Text2;
        } else {
            b.Background = Theme.Transparent; b.BorderBrush = Theme.Transparent;
            icon.Stroke = Theme.Muted; title.Foreground = Theme.Muted; sub.Foreground = Theme.Muted;
        }
    }
    void SwitchToPreparation() { mode = PanelMode.Preparation; UpdateModeTabs(); UpdateVisualState(); }
    void SwitchToOperation() { mode = PanelMode.Operation; UpdateModeTabs(); UpdateVisualState(); }
    void OnMontageReady() { if (mode != PanelMode.Operation) SwitchToOperation(); }

    void AttachPreviewSources() {
        if (bgPreviewImage != null) bgPreviewImage.Source = mainImage;
        if (subPreviewImage != null) subPreviewImage.Source = sideImage;
    }

    void Fail(UiFailure kind, string message, Output alreadyClosing = null) {
        pendingFailure = kind;
        failureMessage = message;
        Reset(message, alreadyClosing);
    }

    void UpdateTimeText(double v) {
        if (timeHours == null) return;
        string full = Stamp(v);
        string total = Stamp(duration);
        var parts = full.Split(':');
        var tparts = total.Split(':');
        if (parts.Length == 3) {
            timeHours.Text = parts[0];
            timeMain.Text = parts[1] + ":" + parts[2];
            timeClockSep.Text = ":";
        }
        if (tparts.Length == 3) timeTotal.Text = "/ " + total;
        if (progCurrent != null) progCurrent.Text = full;
        if (progEnd != null) progEnd.Text = total;
    }

    // ---------- Preparación ----------
    Grid BuildPreparationView() {
        var view = new Grid();
        view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        view.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        prepMainGrid = new Grid { Margin = new Thickness(22, 16, 22, 14) };
        prepMainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.16, GridUnitType.Star) });
        prepMainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.84, GridUnitType.Star) });

        var left = new StackPanel();
        var right = new StackPanel();
        Grid.SetColumn(right, 1);
        prepMainGrid.Children.Add(left); prepMainGrid.Children.Add(right);

        // 01 Videos
        var videosBody = new StackPanel();
        TextBlock videosSub;
        var videosHead = BuildSectionHead("01", "Videos del montaje", "Dos archivos MP4 locales. El fondo va al centro; el mismo video de subtítulos alimenta ambos laterales.", out videosSub);
        prepSecSubs.Add(videosSub);
        videosBody.Children.Add(videosHead);
        var dzGrid = new Grid();
        dzGrid.ColumnDefinitions.Add(new ColumnDefinition()); dzGrid.ColumnDefinitions.Add(new ColumnDefinition());
        bgCard = BuildFileCard(true, background, out bgName, out bgMeta, out bgNote, out bgChip, out bgChoose);
        subCard = BuildFileCard(false, subtitles, out subName, out subMeta, out subNote, out subChip, out subChoose);
        bgCard.Margin = new Thickness(0, 0, 6, 0); subCard.Margin = new Thickness(6, 0, 0, 0);
        dzGrid.Children.Add(bgCard); dzGrid.Children.Add(subCard); Grid.SetColumn(subCard, 1);
        videosBody.Children.Add(dzGrid);
        videosBody.Children.Add(BuildAudioStrip());
        var videosCard = Theme.Card(videosBody, new Thickness(0, 0, 8, 12), new Thickness(16, 12, 16, 14));
        prepCards.Add(videosCard); left.Children.Add(videosCard);

        // 02 Pantallas
        var screensBody = new StackPanel();
        TextBlock screensSub;
        var screensHead = BuildSectionHead("02", "Pantallas y salidas", "La pantalla principal queda libre para el operador. Lateral 2 es opcional y comparte la señal de subtítulos de Lateral 1.", out screensSub);
        prepSecSubs.Add(screensSub);
        screensBody.Children.Add(screensHead);
        rowCenter = BuildScreenRow(true, center, "Centro", "video de fondos", out centerMeta, out centerChip, out centerBtn);
        rowSide1 = BuildScreenRow(true, side1, "Lateral 1", "video de subtítulos", out side1Meta, out side1Chip, out side1Btn);
        rowSide2 = BuildScreenRow(true, side2, "Lateral 2", "opcional, misma señal", out side2Meta, out side2Chip, out side2Btn);
        rowCenter.Margin = new Thickness(0, 0, 0, 6);
        rowSide1.Margin = new Thickness(0, 0, 0, 6);
        rowSide2.Margin = new Thickness(0, 0, 0, 6);
        screensBody.Children.Add(rowCenter); screensBody.Children.Add(rowSide1); screensBody.Children.Add(rowSide2);
        screensBody.Children.Add(BuildReservedRow());
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
        var identify = Theme.SecondaryButton("Identificar pantallas", IconEye);
        identify.Padding = new Thickness(12, 0, 12, 0);
        identify.Click += delegate { Identify(); UpdateVisualState(); };
        var calib = Theme.GhostButton("Escuadra de calibración", IconCalib);
        calib.IsEnabled = false; calib.Margin = new Thickness(8, 0, 8, 0);
        calib.ToolTip = "Escuadra de calibración: lote separado, issue #2. No disponible en esta entrega.";
        var calibChip = new ChipView(); calibChip.Violet("Issue #2 · lote aparte");
        actions.Children.Add(identify); actions.Children.Add(calib); actions.Children.Add(calibChip.Box);
        screensBody.Children.Add(actions);
        var screensCard = Theme.Card(screensBody, new Thickness(0), new Thickness(16, 12, 16, 14));
        prepCards.Add(screensCard); left.Children.Add(screensCard);

        // Estado de salidas
        var outBody = new StackPanel();
        var outHeadGrid = new Grid();
        outHeadGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        outHeadGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var outHeadCopy = new StackPanel();
        outHeadCopy.Children.Add(Theme.Txt("Estado de cada salida", 17, Theme.Text, Theme.FontDisplay, FontWeights.SemiBold));
        var outSub = Theme.Txt("Las salidas permanecen en negro hasta reproducir.", 11.5, Theme.Muted);
        outSub.Margin = new Thickness(0, 3, 0, 0); outSub.TextWrapping = TextWrapping.Wrap;
        outHeadCopy.Children.Add(outSub);
        outHeadGrid.Children.Add(outHeadCopy);
        outputsSummaryChip = new ChipView(); outputsSummaryChip.Amber("3 salidas · en negro");
        outHeadGrid.Children.Add(outputsSummaryChip.Box); Grid.SetColumn(outputsSummaryChip.Box, 1);
        outHeadGrid.Margin = new Thickness(0, 0, 0, 10);
        outBody.Children.Add(outHeadGrid);

        prepAlert = new Border {
            Background = Theme.RedSoft, BorderBrush = Theme.RedBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 0, 0, 10),
            Visibility = Visibility.Collapsed
        };
        var alertGrid = new Grid();
        alertGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        alertGrid.ColumnDefinitions.Add(new ColumnDefinition());
        var alertIcon = Theme.Icon(IconWarning, 16, Theme.Red);
        alertIcon.Margin = new Thickness(0, 2, 8, 0); alertIcon.VerticalAlignment = VerticalAlignment.Top;
        alertGrid.Children.Add(alertIcon);
        prepAlertText = Theme.Txt("", 12, Theme.Frozen(255, 212, 207));
        prepAlertText.TextWrapping = TextWrapping.Wrap; prepAlertText.Margin = new Thickness(24, 0, 0, 0);
        alertGrid.Children.Add(prepAlertText); Grid.SetColumn(prepAlertText, 1);
        prepAlert.Child = alertGrid;
        outBody.Children.Add(prepAlert);

        var tilesGrid = new Grid();
        tilesGrid.ColumnDefinitions.Add(new ColumnDefinition()); tilesGrid.ColumnDefinitions.Add(new ColumnDefinition()); tilesGrid.ColumnDefinitions.Add(new ColumnDefinition());
        var tileC = BuildPrepTile("Centro", out tileCenter, out tileFlagCenter, out tileStateCenter);
        var tileS1 = BuildPrepTile("Lateral 1", out tileSide1, out tileFlagSide1, out tileStateSide1);
        var tileS2 = BuildPrepTile("Lateral 2", out tileSide2, out tileFlagSide2, out tileStateSide2);
        tileC.Margin = new Thickness(0, 0, 5, 0); tileS1.Margin = new Thickness(5, 0, 5, 0); tileS2.Margin = new Thickness(5, 0, 0, 0);
        tilesGrid.Children.Add(tileC); tilesGrid.Children.Add(tileS1); Grid.SetColumn(tileS1, 1); tilesGrid.Children.Add(tileS2); Grid.SetColumn(tileS2, 2);
        outBody.Children.Add(tilesGrid);
        var lateralNote = Theme.Txt("Lateral 1 y Lateral 2 muestran el mismo video de subtítulos. Si ambos usan un distribuidor HDMI, asigne solo Lateral 1.", 11, Theme.Muted);
        lateralNote.TextWrapping = TextWrapping.Wrap; lateralNote.Margin = new Thickness(0, 10, 0, 0);
        outBody.Children.Add(lateralNote);
        prepStatusNote = Theme.Txt("", 11, Theme.Muted);
        prepStatusNote.TextWrapping = TextWrapping.Wrap; prepStatusNote.Margin = new Thickness(0, 8, 0, 0);
        outBody.Children.Add(prepStatusNote);
        var outputsCard = Theme.Card(outBody, new Thickness(8, 0, 0, 12), new Thickness(16, 12, 16, 14));
        prepCards.Add(outputsCard); right.Children.Add(outputsCard);

        // Antes de operar
        var checkBody = new StackPanel();
        checkBody.Children.Add(Theme.Txt("Antes de operar", 17, Theme.Text, Theme.FontDisplay, FontWeights.SemiBold));
        var checkGap = new Border { Height = 8 }; checkBody.Children.Add(checkGap);
        chkFiles = BuildCheckRow("Dos archivos MP4 locales", "El fondo y los subtítulos se abren sin errores.");
        chkScreens = BuildCheckRow("Pantallas asignadas sin usar la principal", "Compruebe el orden con «Identificar pantallas».");
        chkDuration = BuildCheckRow("Duraciones compatibles", "Se comprueba al preparar.");
        chkBlack = BuildCheckRow("Ensayo pendiente de salidas físicas", "Use «Probar en ventanas» antes de abrir los proyectores.");
        checkBody.Children.Add(BuildCheckRowHost(chkFiles));
        checkBody.Children.Add(BuildCheckRowHost(chkScreens));
        checkBody.Children.Add(BuildCheckRowHost(chkDuration));
        checkBody.Children.Add(BuildCheckRowHost(chkBlack));
        var checkCard = Theme.Card(checkBody, new Thickness(8, 0, 0, 0), new Thickness(16, 12, 16, 14));
        prepCards.Add(checkCard); right.Children.Add(checkCard);

        scroll.Content = prepMainGrid;
        view.Children.Add(scroll);
        Grid.SetRow(scroll, 0);

        // Pie
        prepFooter = new Border {
            Background = Theme.Frozen(9, 13, 18), BorderBrush = Theme.Line, BorderThickness = new Thickness(0, 1, 0, 0),
            Padding = new Thickness(24, 10, 24, 10)
        };
        var footGrid = new Grid();
        footGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var leftFoot = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        flowFiles = BuildFlowStep("1", "Videos", leftFoot, out flowDotFiles);
        AddFlowSep(leftFoot);
        flowScreens = BuildFlowStep("2", "Pantallas", leftFoot, out flowDotScreens);
        AddFlowSep(leftFoot);
        flowRun = BuildFlowStep("3", "Probar y guardar", leftFoot, out flowDotRun);
        prepSummary = Theme.Txt("2 videos · 3 salidas · 1 pista de audio", 10.5, Theme.Muted);
        prepSummary.Margin = new Thickness(12, 0, 0, 0); prepSummary.VerticalAlignment = VerticalAlignment.Center;
        leftFoot.Children.Add(prepSummary);
        footGrid.Children.Add(leftFoot);
        var rightFoot = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        probarBtn = Theme.SecondaryButton("Probar en ventanas", IconPreviewWin);
        guardarBtn = Theme.SecondaryButton("Guardar montaje", IconSave);
        prepararBtn = Theme.PrimaryButton("Preparar salidas", IconPlay);
        prepararBtn.MinWidth = 176;
        probarBtn.Margin = new Thickness(0, 0, 8, 0); guardarBtn.Margin = new Thickness(0, 0, 8, 0);
        prepFootButtons.Add(probarBtn); prepFootButtons.Add(guardarBtn); prepFootButtons.Add(prepararBtn);
        probarBtn.Click += delegate { Prepare(true); UpdateVisualState(); };
        guardarBtn.Click += delegate { Save(); UpdateVisualState(); };
        prepararBtn.Click += delegate { Prepare(false); UpdateVisualState(); };
        rightFoot.Children.Add(probarBtn); rightFoot.Children.Add(guardarBtn); rightFoot.Children.Add(prepararBtn);
        footGrid.Children.Add(rightFoot); Grid.SetColumn(rightFoot, 1);
        prepFooter.Child = footGrid;
        view.Children.Add(prepFooter); Grid.SetRow(prepFooter, 1);
        return view;
    }

    StackPanel BuildSectionHead(string num, string title, string sub, out TextBlock subText) {
        var head = new StackPanel();
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        var numChip = new ChipView(); numChip.Aqua(num);
        numChip.Box.Padding = new Thickness(6, 2, 6, 2); numChip.Box.Margin = new Thickness(0, 0, 8, 0);
        row.Children.Add(numChip.Box);
        var t = Theme.Txt(title, 17, Theme.Text, Theme.FontDisplay, FontWeights.SemiBold);
        t.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(t);
        head.Children.Add(row);
        subText = Theme.Txt(sub, 11.5, Theme.Muted);
        subText.TextWrapping = TextWrapping.Wrap; subText.Margin = new Thickness(0, 4, 0, 10);
        head.Children.Add(subText);
        return head;
    }

    Border BuildFileCard(bool main, TextBox field, out TextBlock name, out TextBlock meta, out TextBlock note, out ChipView chip, out Button choose) {
        var card = new Border {
            Background = Theme.Frozen(10, 14, 19), BorderBrush = Theme.LineStrong, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), Padding = new Thickness(11), MinHeight = 118,
            AllowDrop = true
        };
        var sp = new StackPanel();
        var top = new Grid();
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var role = new StackPanel { Orientation = Orientation.Horizontal };
        var dot = new Border { Width = 7, Height = 7, CornerRadius = new CornerRadius(2), Background = main ? Theme.Aqua : Theme.Violet, Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };
        if (!main) dot.CornerRadius = new CornerRadius(4);
        role.Children.Add(dot);
        var roleText = Theme.Txt(main ? "FONDO" : "SUBTÍTULOS", 10, Theme.Text2, Theme.FontUi, FontWeights.SemiBold);
        roleText.VerticalAlignment = VerticalAlignment.Center;
        role.Children.Add(roleText);
        top.Children.Add(role);
        var hint = Theme.Txt(main ? "Pantalla central" : "Laterales 1 y 2", 10, Theme.Muted);
        hint.VerticalAlignment = VerticalAlignment.Center;
        top.Children.Add(hint); Grid.SetColumn(hint, 1);
        sp.Children.Add(top);

        var body = new Grid { Margin = new Thickness(0, 8, 0, 8) };
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var icBox = new Border {
            Width = 36, Height = 36, CornerRadius = new CornerRadius(9),
            Background = main ? Theme.AquaSoft : Theme.VioletSoft,
            BorderBrush = main ? Theme.AquaBorder : Theme.VioletBorder, BorderThickness = new Thickness(1),
            Margin = new Thickness(0, 0, 10, 0)
        };
        var ic = Theme.Icon(main ? IconFilm : IconSubs, 18, main ? Theme.Aqua : Theme.Violet);
        ic.HorizontalAlignment = HorizontalAlignment.Center; ic.VerticalAlignment = VerticalAlignment.Center;
        icBox.Child = ic;
        body.Children.Add(icBox);
        var copy = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        name = Theme.Txt("", 12.5, Theme.Text, Theme.FontUi, FontWeights.SemiBold);
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        meta = Theme.Mono("", 10, Theme.Muted);
        meta.TextTrimming = TextTrimming.CharacterEllipsis;
        meta.Margin = new Thickness(0, 2, 0, 0);
        copy.Children.Add(name); copy.Children.Add(meta);
        body.Children.Add(copy); Grid.SetColumn(copy, 1);
        sp.Children.Add(body);

        var foot = new Grid();
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        note = Theme.Txt("", 10, Theme.Muted); note.TextTrimming = TextTrimming.CharacterEllipsis; note.VerticalAlignment = VerticalAlignment.Center;
        foot.Children.Add(note);
        var rightFoot = new StackPanel { Orientation = Orientation.Horizontal };
        chip = new ChipView(); rightFoot.Children.Add(chip.Box);
        choose = new Button {
            Content = Theme.Txt("Cambiar", 11, Theme.Aqua, Theme.FontUi, FontWeights.SemiBold),
            Background = Theme.Transparent, BorderThickness = new Thickness(0), Padding = new Thickness(6, 2, 2, 2),
            Cursor = Cursors.Hand, Template = Theme.ButtonTemplate(Theme.Transparent, 6), Margin = new Thickness(6, 0, 0, 0)
        };
        AutomationProperties.SetName(choose, main ? "Elegir video de fondos" : "Elegir video de subtítulos");
        var capturedField = field;
        choose.Click += delegate { PickFile(capturedField); };
        card.AllowDrop = true;
        card.PreviewDragOver += delegate(object s, DragEventArgs e) {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        };
        card.PreviewDrop += delegate(object s, DragEventArgs e) {
            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length == 1) capturedField.Text = files[0];
            e.Handled = true;
        };
        rightFoot.Children.Add(choose);
        foot.Children.Add(rightFoot); Grid.SetColumn(rightFoot, 1);
        sp.Children.Add(foot);
        card.Child = sp;
        return card;
    }

    void PickFile(TextBox field) {
        var f = new Microsoft.Win32.OpenFileDialog { Filter = "Video MP4 (*.mp4)|*.mp4", CheckFileExists = true };
        if (f.ShowDialog() == true) field.Text = f.FileName;
    }

    Border BuildAudioStrip() {
        var b = new Border {
            Background = Theme.Frozen(8, 12, 17), BorderBrush = Theme.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 10, 0, 0)
        };
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var ic = Theme.Icon(IconSpeaker, 17, Theme.Amber); ic.VerticalAlignment = VerticalAlignment.Center; ic.Margin = new Thickness(0, 0, 10, 0);
        grid.Children.Add(ic);
        var copy = new StackPanel();
        copy.Children.Add(Theme.Txt("Audio de una sola pista", 12, Theme.Text, Theme.FontUi, FontWeights.SemiBold));
        copy.Children.Add(Theme.Txt("Solo el video de fondos lleva sonido. Los subtítulos se muestran sin audio en ambos laterales.", 10.5, Theme.Muted));
        grid.Children.Add(copy); Grid.SetColumn(copy, 1);
        var switchRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        var sw = new ToggleButton { Width = 36, Height = 20, Template = Theme.SwitchTemplate(), Cursor = Cursors.Hand };
        AutomationProperties.SetName(sw, "Silenciar audio del fondo");
        sw.Click += delegate { mute.IsChecked = sw.IsChecked == true; UpdateVisualState(); };
        muteToggle = sw;
        var lbl = Theme.Txt("Silenciar fondo", 11.5, Theme.Text2); lbl.Margin = new Thickness(8, 0, 0, 0); lbl.VerticalAlignment = VerticalAlignment.Center;
        switchRow.Children.Add(sw); switchRow.Children.Add(lbl);
        grid.Children.Add(switchRow); Grid.SetColumn(switchRow, 2);
        b.Child = grid;
        return b;
    }

    Border BuildScreenRow(bool assigned, ComboBox combo, string title, string subtitle, out TextBlock meta, out ChipView chip, out Button picker) {
        var row = new Border {
            Background = Theme.Frozen(8, 12, 17), BorderBrush = Theme.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(10, 7, 10, 7)
        };
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var icBox = new Border {
            Width = 32, Height = 32, CornerRadius = new CornerRadius(8), Background = Theme.Surface3,
            BorderBrush = Theme.Line, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 10, 0)
        };
        var ic = Theme.Icon(IconMonitor, 16, subtitle.Contains("subtítulos") ? Theme.Violet : Theme.Text2);
        ic.HorizontalAlignment = HorizontalAlignment.Center; ic.VerticalAlignment = VerticalAlignment.Center;
        icBox.Child = ic; grid.Children.Add(icBox);
        var copy = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        var titleLine = new TextBlock { FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text };
        titleLine.Inlines.Add(new Run(title + " "));
        titleLine.Inlines.Add(new Run("· " + subtitle) { Foreground = Theme.Muted, FontWeight = FontWeights.Normal, FontSize = 10.5 });
        copy.Children.Add(titleLine);
        meta = Theme.Mono("", 10, Theme.Muted); meta.TextTrimming = TextTrimming.CharacterEllipsis;
        copy.Children.Add(meta);
        grid.Children.Add(copy); Grid.SetColumn(copy, 1);
        var right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        chip = new ChipView(); right.Children.Add(chip.Box);
        var pickerBtn = new Button {
            Content = Theme.Icon(IconChevron, 13, Theme.Muted),
            Background = Theme.Transparent, BorderThickness = new Thickness(0), Padding = new Thickness(5, 4, 2, 4),
            Cursor = Cursors.Hand, Template = Theme.ButtonTemplate(Theme.Surface2, 6), Margin = new Thickness(5, 0, 0, 0),
            ToolTip = "Asignar pantalla"
        };
        picker = pickerBtn;
        AutomationProperties.SetName(pickerBtn, "Asignar pantalla para " + title);
        var capturedCombo = combo;
        pickerBtn.Click += delegate { OpenScreenMenu(capturedCombo, pickerBtn); };
        right.Children.Add(pickerBtn);
        grid.Children.Add(right); Grid.SetColumn(right, 2);
        row.Child = grid;
        return row;
    }

    Border BuildReservedRow() {
        var row = new Border {
            Background = Theme.Transparent, BorderBrush = Theme.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(10, 6, 10, 6), Opacity = 0.7
        };
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var icBox = new Border { Width = 28, Height = 28, CornerRadius = new CornerRadius(7), Background = Theme.Surface2, BorderBrush = Theme.Line, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 10, 0) };
        var ic = Theme.Icon(IconLock, 14, Theme.Muted);
        ic.HorizontalAlignment = HorizontalAlignment.Center; ic.VerticalAlignment = VerticalAlignment.Center; icBox.Child = ic;
        grid.Children.Add(icBox);
        var copy = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        copy.Children.Add(Theme.Txt("Pantalla 1 · principal", 11.5, Theme.Text2, Theme.FontUi, FontWeights.SemiBold));
        copy.Children.Add(Theme.Txt("Reservada para el panel de control · no se usa como salida", 10, Theme.Muted));
        grid.Children.Add(copy); Grid.SetColumn(copy, 1);
        row.Child = grid;
        return row;
    }

    void OpenScreenMenu(ComboBox combo, Button target) {
        screenPopupCombo = combo;
        if (screenPopup == null) {
            screenPopup = new Popup { StaysOpen = false, AllowsTransparency = true, Placement = PlacementMode.Bottom };
            screenMenu = new StackPanel();
            screenPopup.Child = new Border {
                Background = Theme.Frozen(16, 24, 33), BorderBrush = Theme.LineStrong, BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10), Padding = new Thickness(6), MinWidth = 250,
                Child = screenMenu
            };
        }
        screenMenu.Children.Clear();
        int count = Math.Max(1, screens == null ? 1 : screens.Length);
        int max = combo.Items.Count;
        for (int i = 0; i < max; i++) {
            int idx = i;
            string label = (string)combo.Items[i];
            var item = new Button {
                Content = Theme.Txt(label, 11.5, i == combo.SelectedIndex ? Theme.Aqua : Theme.Text2, Theme.FontUi, i == combo.SelectedIndex ? FontWeights.SemiBold : FontWeights.Normal),
                Background = i == combo.SelectedIndex ? Theme.AquaSoft : Theme.Transparent,
                BorderThickness = new Thickness(0), Padding = new Thickness(10, 7, 10, 7), HorizontalContentAlignment = HorizontalAlignment.Left,
                Cursor = Cursors.Hand, Template = Theme.ButtonTemplate(Theme.Surface2, 7)
            };
            item.Click += delegate {
                screenPopup.IsOpen = false;
                combo.SelectedIndex = idx;
                UpdateVisualState();
            };
            screenMenu.Children.Add(item);
        }
        screenPopup.PlacementTarget = target;
        screenPopup.IsOpen = true;
    }

    Border BuildPrepTile(string title, out Border preview, out TextBlock flag, out TextBlock state) {
        var sp = new StackPanel();
        preview = new Border {
            Height = 68, CornerRadius = new CornerRadius(9), Background = Theme.Frozen(3, 5, 7),
            BorderBrush = Theme.Line, BorderThickness = new Thickness(1), Padding = new Thickness(0)
        };
        var inner = new Grid();
        var tri = Theme.Icon("M12 3 L20 18 H4 Z", 20, Theme.Frozen(43, 58, 73));
        tri.HorizontalAlignment = HorizontalAlignment.Center; tri.VerticalAlignment = VerticalAlignment.Center;
        inner.Children.Add(tri);
        flag = Theme.Mono("", 8, Theme.Muted);
        flag.HorizontalAlignment = HorizontalAlignment.Left; flag.VerticalAlignment = VerticalAlignment.Bottom;
        flag.Margin = new Thickness(6, 0, 0, 6);
        inner.Children.Add(flag);
        preview.Child = inner;
        sp.Children.Add(preview);
        sp.Children.Add(Theme.Txt(title, 11, Theme.Text, Theme.FontUi, FontWeights.SemiBold));
        state = Theme.Txt("", 10, Theme.Muted);
        ((TextBlock)sp.Children[1]).Margin = new Thickness(0, 5, 0, 0);
        sp.Children.Add(state);
        var b = new Border { Child = sp };
        return b;
    }

    Border BuildCheckRowHost(CheckView row) {
        var grid = new Grid { Margin = new Thickness(0, 0, 0, 7) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.IconBox.Margin = new Thickness(0, 1, 8, 0); row.IconBox.VerticalAlignment = VerticalAlignment.Top;
        grid.Children.Add(row.IconBox);
        var copy = new StackPanel();
        copy.Children.Add(row.Title); copy.Children.Add(row.Detail);
        row.Title.FontSize = 11.5; row.Title.Foreground = Theme.Text2; row.Title.TextWrapping = TextWrapping.Wrap;
        row.Detail.FontSize = 10; row.Detail.Foreground = Theme.Muted; row.Detail.TextWrapping = TextWrapping.Wrap; row.Detail.Margin = new Thickness(0, 1, 0, 0);
        grid.Children.Add(copy); Grid.SetColumn(copy, 1);
        return (Border)new Border { Child = grid };
    }
    CheckView BuildCheckRow(string title, string detail) {
        var row = new CheckView();
        row.IconBox = new Border { Width = 17, Height = 17, CornerRadius = new CornerRadius(9), Background = Theme.AquaSoft, BorderBrush = Theme.AquaBorder, BorderThickness = new Thickness(1) };
        row.Icon = Theme.Icon(IconCheck, 10, Theme.Aqua, 2.4, false);
        row.Icon.HorizontalAlignment = HorizontalAlignment.Center; row.Icon.VerticalAlignment = VerticalAlignment.Center;
        row.IconBox.Child = row.Icon;
        row.Title = Theme.Txt(title, 11.5, Theme.Text2, Theme.FontUi, FontWeights.Normal);
        row.Detail = Theme.Txt(detail, 10, Theme.Muted);
        return row;
    }

    TextBlock BuildFlowStep(string num, string label, System.Windows.Controls.Panel parent, out Border dot) {
        var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        dot = new Border { Width = 20, Height = 20, CornerRadius = new CornerRadius(10), Background = Theme.Surface3, BorderBrush = Theme.Line, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 6, 0) };
        var dnum = Theme.Mono(num, 9, Theme.Muted); dnum.HorizontalAlignment = HorizontalAlignment.Center; dnum.VerticalAlignment = VerticalAlignment.Center;
        dot.Child = dnum;
        var text = Theme.Txt(label, 11, Theme.Muted);
        row.Children.Add(dot); row.Children.Add(text);
        parent.Children.Add(row);
        return text;
    }
    void AddFlowSep(System.Windows.Controls.Panel parent) {
        parent.Children.Add(new Border { Width = 14, Height = 1, Background = Theme.LineStrong, Margin = new Thickness(8, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center });
    }

    // ---------- Operación en vivo ----------
    Grid BuildOperationView() {
        var view = new Grid { Margin = new Thickness(22, 14, 22, 14) };
        view.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        view.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        // Franja de estado
        opBand = new Border {
            Background = Theme.Surface, BorderBrush = Theme.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(13), Padding = new Thickness(13, 9, 13, 9)
        };
        var bandGrid = new Grid();
        bandGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bandGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bandGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bandGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var bandIconBox = new Border { Width = 34, Height = 34, CornerRadius = new CornerRadius(9), Background = Theme.AquaSoft, BorderBrush = Theme.AquaBorder, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 11, 0), VerticalAlignment = VerticalAlignment.Center };
        var bandIcon = Theme.Icon(IconPlay, 16, Theme.Aqua, 1.8, true);
        bandIcon.HorizontalAlignment = HorizontalAlignment.Center; bandIcon.VerticalAlignment = VerticalAlignment.Center;
        bandIconBox.Child = bandIcon; bandGrid.Children.Add(bandIconBox);
        var bandCopy = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        bandTitle = Theme.Txt("EN VIVO", 12.5, Theme.AquaStrong, Theme.FontDisplay, FontWeights.SemiBold);
        bandMsg = Theme.Txt("", 11, Theme.Text2); bandMsg.TextWrapping = TextWrapping.Wrap;
        bandCopy.Children.Add(bandTitle); bandCopy.Children.Add(bandMsg);
        bandGrid.Children.Add(bandCopy); Grid.SetColumn(bandCopy, 1);
        var bandMeta = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 0, 10, 0) };
        bandAudioMeta = Theme.Txt("Audio: fondo · 1 pista", 10.5, Theme.Text2); bandAudioMeta.HorizontalAlignment = HorizontalAlignment.Right;
        var bandMeta2 = Theme.Txt("Subtítulos ×2 · mismo reproductor", 10.5, Theme.Muted); bandMeta2.HorizontalAlignment = HorizontalAlignment.Right;
        bandMeta.Children.Add(bandAudioMeta); bandMeta.Children.Add(bandMeta2);
        bandGrid.Children.Add(bandMeta); Grid.SetColumn(bandMeta, 2);
        goPrepBtn = Theme.SecondaryButton("Ir a Preparación", IconArrow);
        goPrepBtn.MinHeight = 34; goPrepBtn.Padding = new Thickness(10, 0, 10, 0); goPrepBtn.Visibility = Visibility.Collapsed;
        goPrepBtn.Click += delegate { SwitchToPreparation(); };
        bandGrid.Children.Add(goPrepBtn); Grid.SetColumn(goPrepBtn, 3);
        opBand.Child = bandGrid;
        view.Children.Add(opBand); Grid.SetRow(opBand, 0);

        // Escenario: previews + transporte
        opStageGrid = new Grid { Margin = new Thickness(0, 12, 0, 12) };
        previewColDef = new ColumnDefinition { Width = new GridLength(308) };
        opStageGrid.ColumnDefinitions.Add(previewColDef);
        opStageGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetRow(opStageGrid, 1); view.Children.Add(opStageGrid);

        previewsPanel = new Border {
            Background = Theme.PreviewBrush, BorderBrush = Theme.Frozen(45, 62, 80), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(20), Padding = new Thickness(14), Margin = new Thickness(0, 0, 0, 0)
        };
        var previewStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        previewsHeadGrid = new Grid { Margin = new Thickness(0, 0, 0, 8) };
        previewsHeadGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        previewsHeadGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var phCopy = new StackPanel();
        previewsTitle = Theme.Txt("VISTAS PREVIAS", 10, Theme.Aqua, Theme.FontMono, FontWeights.SemiBold);
        previewsTitle.Text = "VISTAS PREVIAS";
        previewSubText = Theme.Txt("Vista local del reproductor; no confirma lo que muestran los proyectores.", 10, Theme.Muted);
        previewSubText.TextWrapping = TextWrapping.Wrap; previewSubText.Margin = new Thickness(0, 3, 0, 0);
        phCopy.Children.Add(previewsTitle); phCopy.Children.Add(previewSubText);
        previewsHeadGrid.Children.Add(phCopy);
        var opOnly = new ChipView(); opOnly.Violet("Solo operador"); previewsHeadGrid.Children.Add(opOnly.Box); Grid.SetColumn(opOnly.Box, 1);
        previewStack.Children.Add(previewsHeadGrid);

        previewNote = new Border {
            Background = Theme.AmberSoft, BorderBrush = Theme.AmberBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9), Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 0, 0, 8),
            Visibility = Visibility.Collapsed
        };
        previewNoteText = Theme.Txt("", 10.5, Theme.Frozen(255, 227, 184)); previewNoteText.TextWrapping = TextWrapping.Wrap;
        previewNote.Child = previewNoteText;
        previewStack.Children.Add(previewNote);

        pvBgCard = BuildPreviewCard(true, out pvBgScreen, out bgPreviewImage, out pvBgFlag, out pvBgEmpty, out pvBgEmptyTitle, out pvBgEmptyText, out pvBgLoading, out pvBgChip, out pvBgFootSmall);
        pvSubCard = BuildPreviewCard(false, out pvSubScreen, out subPreviewImage, out pvSubFlag, out pvSubEmpty, out pvSubEmptyTitle, out pvSubEmptyText, out pvSubLoading, out pvSubChip, out pvSubFootSmall);
        pvSubEnded = new Border {
            Background = Theme.Frozen(4, 6, 9), Visibility = Visibility.Collapsed, Child = BuildCenteredMessage("Subtítulos finalizados", "Laterales en negro hasta retroceder antes del final.")
        };
        Grid.SetRow(pvSubEnded, 0); Grid.SetColumnSpan(pvSubEnded, 3);
        ((Grid)pvSubScreen.Child).Children.Add(pvSubEnded);
        pvBgCard.Margin = new Thickness(0, 0, 0, 10);
        previewStack.Children.Add(pvBgCard); previewStack.Children.Add(pvSubCard);
        previewsPanel.Child = previewStack;
        opStageGrid.Children.Add(previewsPanel);

        // Transporte
        transportCard = new Border {
            Background = Theme.TransportBrush, BorderBrush = Theme.Frozen(45, 62, 80), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(20), Padding = new Thickness(18, 18, 18, 20), Margin = new Thickness(14, 0, 0, 0)
        };
        var trStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        var trHead = new Grid();
        trHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        trHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var trHeadCopy = new StackPanel();
        trHeadCopy.Children.Add(Theme.Txt("TIEMPO COMÚN", 10, Theme.Aqua, Theme.FontMono, FontWeights.SemiBold));
        var trSub = Theme.Txt("Un solo reloj mueve el fondo y el video de subtítulos de ambos laterales.", 11, Theme.Muted);
        trSub.Margin = new Thickness(0, 3, 0, 0); trSub.TextWrapping = TextWrapping.Wrap;
        trHeadCopy.Children.Add(trSub); trHead.Children.Add(trHeadCopy);
        var trChips = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };
        chipBg = new ChipView(); chipSub = new ChipView();
        chipBg.Aqua("Fondos"); chipSub.Violet("Subtítulos ×2");
        chipBg.Box.Margin = new Thickness(0, 0, 5, 0);
        trChips.Children.Add(chipBg.Box); trChips.Children.Add(chipSub.Box);
        trHead.Children.Add(trChips); Grid.SetColumn(trChips, 1);
        trStack.Children.Add(trHead);

        var timeRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 15, 0, 4) };
        timeHours = Theme.Mono("00", 38, Theme.Frozen(102, 120, 138));
        timeHours.VerticalAlignment = VerticalAlignment.Bottom; timeHours.Margin = new Thickness(0, 0, 2, 8);
        timeClockSep = Theme.Mono(":", 42, Theme.Frozen(61, 78, 96));
        timeClockSep.VerticalAlignment = VerticalAlignment.Bottom; timeClockSep.Margin = new Thickness(0, 0, 2, 5);
        timeMain = Theme.Mono("00:00", 104, Theme.White); timeMain.FontWeight = FontWeights.SemiBold;
        timeMain.VerticalAlignment = VerticalAlignment.Bottom;
        timeTotal = Theme.Mono("/ 00:00:00", 20, Theme.Muted); timeTotal.VerticalAlignment = VerticalAlignment.Bottom; timeTotal.Margin = new Thickness(8, 0, 0, 12);
        timeRow.Children.Add(timeHours); timeRow.Children.Add(timeClockSep); timeRow.Children.Add(timeMain); timeRow.Children.Add(timeTotal);
        trStack.Children.Add(timeRow);

        seek.Template = Theme.SliderTemplate();
        seek.Height = 26; seek.Margin = new Thickness(0, 4, 0, 0); seek.Foreground = Theme.Aqua;
        seek.IsMoveToPointEnabled = true; seek.Focusable = true;
        AutomationProperties.SetName(seek, "Avance del montaje");
        trStack.Children.Add(seek);
        var progLabels = new Grid { Margin = new Thickness(2, 2, 2, 0) };
        progLabels.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        progLabels.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        progCurrent = Theme.Mono("00:00:00", 10.5, Theme.Muted);
        progEnd = Theme.Mono("00:00:00", 10.5, Theme.Muted);
        progLabels.Children.Add(progCurrent); progLabels.Children.Add(progEnd); Grid.SetColumn(progEnd, 1);
        trStack.Children.Add(progLabels);

        controlsPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 12, 0, 0) };
        restart = BuildTransportIconButton("Inicio", IconRestart, 54);
        back = BuildTransportJump("−1 min", "Ambos videos", IconBack, 118);
        play = BuildTransportPrimary("Reproducir", IconPlay);
        pause = BuildTransportPrimary("Pausar", IconPause);
        var playHost = new Grid { Margin = new Thickness(5, 0, 5, 0) };
        playHost.Children.Add(play); playHost.Children.Add(pause);
        forward = BuildTransportJump("+1 min", "Ambos videos", IconForward, 118);
        black = Theme.SecondaryButton("Negro", IconEyeOff); black.Visibility = Visibility.Collapsed;
        blackVisual = BuildTransportBlack();
        stopBtn = BuildTransportStop();
        restart.Margin = new Thickness(0, 0, 5, 0);
        pause.Visibility = Visibility.Collapsed;
        forward.Margin = new Thickness(5, 0, 0, 0);
        blackVisual.Margin = new Thickness(10, 0, 0, 0);
        stopBtn.Margin = new Thickness(5, 0, 0, 0);
        controlsPanel.Children.Add(restart); controlsPanel.Children.Add(back); controlsPanel.Children.Add(playHost);
        controlsPanel.Children.Add(forward); controlsPanel.Children.Add(blackVisual); controlsPanel.Children.Add(stopBtn);
        trStack.Children.Add(controlsPanel);
        hintText = Theme.Txt("Esc detiene las salidas · Negro y pausa son controles separados · Reproducir/Reanudar también revela las salidas · Arrastre la barra para saltar", 10.5, Theme.Muted);
        hintText.TextAlignment = TextAlignment.Center; hintText.TextWrapping = TextWrapping.Wrap; hintText.Margin = new Thickness(0, 10, 0, 0);
        trStack.Children.Add(hintText);
        transportCard.Child = trStack;
        opStageGrid.Children.Add(transportCard); Grid.SetColumn(transportCard, 1);

        // Salidas inferiores
        var outGrid = new Grid();
        outGrid.ColumnDefinitions.Add(new ColumnDefinition()); outGrid.ColumnDefinitions.Add(new ColumnDefinition()); outGrid.ColumnDefinitions.Add(new ColumnDefinition());
        outCardCenter = BuildOpOutputCard("Centro · fondos", "Pantalla central", false, out outAccentCenter, out outMetaCenter, out outChipCenter);
        outCardSide1 = BuildOpOutputCard("Lateral 1 · subtítulos", "Pantalla lateral 1", true, out outAccentSide1, out outMetaSide1, out outChipSide1);
        outCardSide2 = BuildOpOutputCard("Lateral 2 · subtítulos", "Pantalla lateral 2", true, out outAccentSide2, out outMetaSide2, out outChipSide2);
        outCardCenter.Margin = new Thickness(0, 0, 6, 0); outCardSide1.Margin = new Thickness(6, 0, 6, 0); outCardSide2.Margin = new Thickness(6, 0, 0, 0);
        outGrid.Children.Add(outCardCenter); outGrid.Children.Add(outCardSide1); Grid.SetColumn(outCardSide1, 1); outGrid.Children.Add(outCardSide2); Grid.SetColumn(outCardSide2, 2);
        view.Children.Add(outGrid); Grid.SetRow(outGrid, 2);

        // Acciones del motor y de la vista
        play.Click += delegate { Play(); };
        pause.Click += delegate { Pause(); };
        restart.Click += delegate { Jump(0); };
        back.Click += delegate { Jump(Current - 60); };
        forward.Click += delegate { Jump(Current + 60); };
        black.Click += delegate { ToggleBlack(); };
        blackVisual.Click += delegate { ToggleBlack(); };
        stopBtn.Click += delegate { Reset("Salidas cerradas."); SwitchToPreparation(); };
        return view;
    }

    Border BuildPreviewCard(bool main, out Border screen, out Image image, out Border flag, out Border empty, out TextBlock emptyTitle, out TextBlock emptyText, out Border loading, out ChipView chip, out TextBlock footSmall) {
        screen = new Border {
            Background = Theme.BlackOverlay, BorderBrush = Theme.LineStrong, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), ClipToBounds = true, Height = 153
        };
        var grid = new Grid();
        image = new Image { Stretch = Stretch.Uniform, SnapsToDevicePixels = true };
        RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.LowQuality);
        grid.Children.Add(image);

        empty = new Border { Background = Theme.Frozen(5, 8, 11), Visibility = Visibility.Collapsed };
        var emptyStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        emptyTitle = Theme.Txt("Sin archivo", 12, Theme.Text2, Theme.FontUi, FontWeights.SemiBold); emptyTitle.TextAlignment = TextAlignment.Center;
        emptyText = Theme.Txt("Cargue un MP4 en Preparación", 10, Theme.Muted); emptyText.TextAlignment = TextAlignment.Center; emptyText.Margin = new Thickness(0, 2, 0, 0);
        emptyStack.Children.Add(emptyTitle); emptyStack.Children.Add(emptyText);
        empty.Child = emptyStack; grid.Children.Add(empty);

        loading = new Border { Background = Theme.Frozen(5, 8, 11), Visibility = Visibility.Collapsed, Child = BuildCenteredMessage("Cargando video…", "Esperando al reproductor local") };
        grid.Children.Add(loading);

        flag = new Border {
            Background = Theme.Amber, BorderBrush = Theme.Frozen(255, 224, 176), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(4), Padding = new Thickness(5, 2, 5, 2), HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 6, 6, 0), Visibility = Visibility.Collapsed,
            Child = Theme.Mono("SALIDA OCULTA", 8, Theme.Frozen(42, 8, 5)) 
        };
        grid.Children.Add(flag);
        screen.Child = grid;

        var card = new StackPanel();
        card.Children.Add(screen);
        var foot = new Grid { Margin = new Thickness(0, 6, 2, 0) };
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var name = Theme.Txt(main ? "Fondos (centro)" : "Subtítulos (laterales 1 y 2)", 11.5, Theme.Text, Theme.FontUi, FontWeights.SemiBold);
        name.TextWrapping = TextWrapping.Wrap;
        foot.Children.Add(name);
        chip = new ChipView(); chip.Aqua("Reproduciendo");
        foot.Children.Add(chip.Box); Grid.SetColumn(chip.Box, 1);
        footSmall = Theme.Txt(main ? "Un reproductor · pantalla central" : "Un reproductor · misma señal en ambos laterales", 9.5, Theme.Muted);
        footSmall.TextWrapping = TextWrapping.Wrap; footSmall.Margin = new Thickness(0, 3, 0, 0);
        foot.RowDefinitions.Add(new RowDefinition()); foot.RowDefinitions.Add(new RowDefinition());
        card.Children.Add(foot); Grid.SetRow(footSmall, 1); Grid.SetColumnSpan(footSmall, 2); foot.Children.Add(footSmall);
        return new Border { Child = card };
    }

    static Border BuildCenteredMessage(string title, string detail) {
        var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        var t = Theme.Txt(title, 12, Theme.Text2, Theme.FontUi, FontWeights.SemiBold); t.TextAlignment = TextAlignment.Center;
        var d = Theme.Txt(detail, 10, Theme.Muted); d.TextAlignment = TextAlignment.Center; d.Margin = new Thickness(0, 3, 0, 0); d.TextWrapping = TextWrapping.Wrap;
        sp.Children.Add(t); sp.Children.Add(d);
        return new Border { Child = sp, Background = Theme.Frozen(5, 8, 11) };
    }

    Button BuildTransportIconButton(string label, string icon, double width) {
        var content = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
        var ic = Theme.Icon(icon, 19, Theme.Text2); ic.HorizontalAlignment = HorizontalAlignment.Center;
        var t = Theme.Txt(label, 9.5, Theme.Muted); t.HorizontalAlignment = HorizontalAlignment.Center; t.Margin = new Thickness(0, 3, 0, 0);
        content.Children.Add(ic); content.Children.Add(t);
        var b = new Button {
            Content = content, Width = width, Height = 62, Background = Theme.Frozen(23, 35, 48), BorderBrush = Theme.LineStrong,
            BorderThickness = new Thickness(1), Padding = new Thickness(4), Cursor = Cursors.Hand,
            Template = Theme.ButtonTemplate(Theme.ButtonHover, 12), ToolTip = "Volver al inicio de ambos videos"
        };
        AutomationProperties.SetName(b, label);
        return b;
    }
    Button BuildTransportJump(string label, string sub, string icon, double width) {
        var content = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        var ic = Theme.Icon(icon, 17, Theme.Text2); ic.Margin = new Thickness(0, 0, 6, 0); ic.VerticalAlignment = VerticalAlignment.Center;
        var t = Theme.Mono(label, 16, Theme.Text); t.FontWeight = FontWeights.SemiBold; t.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(ic); row.Children.Add(t);
        var s = Theme.Txt(sub, 9.5, Theme.Muted); s.HorizontalAlignment = HorizontalAlignment.Center; s.Margin = new Thickness(0, 2, 0, 0);
        content.Children.Add(row); content.Children.Add(s);
        var b = new Button {
            Content = content, Width = width, Height = 62, Background = Theme.Frozen(23, 35, 48), BorderBrush = Theme.LineStrong,
            BorderThickness = new Thickness(1), Padding = new Thickness(6), Cursor = Cursors.Hand,
            Template = Theme.ButtonTemplate(Theme.ButtonHover, 12), ToolTip = "Mueve ambos videos un minuto"
        };
        AutomationProperties.SetName(b, label);
        return b;
    }
    Button BuildTransportPrimary(string label, string icon) {
        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        var ic = Theme.Icon(icon, 22, Theme.AquaInk, 0, true); ic.VerticalAlignment = VerticalAlignment.Center; ic.Margin = new Thickness(0, 0, 10, 0);
        var t = Theme.Txt(label, 18, Theme.AquaInk, Theme.FontDisplay, FontWeights.SemiBold); t.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(ic); row.Children.Add(t);
        var b = new Button {
            Content = row, Width = 204, Height = 70, Background = Theme.PrimaryBrush, BorderBrush = Theme.AquaStrong,
            BorderThickness = new Thickness(1), Padding = new Thickness(8), Cursor = Cursors.Hand,
            Template = Theme.ButtonTemplate(Theme.PrimaryHoverBrush, 14)
        };
        AutomationProperties.SetName(b, label);
        return b;
    }
    Button BuildTransportBlack() {
        var content = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
        var ic = Theme.Icon(IconEyeOff, 19, Theme.Frozen(255, 185, 178)); ic.HorizontalAlignment = HorizontalAlignment.Center;
        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 3, 0, 0) };
        blackLabel = Theme.Txt("Negro", 12.5, Theme.Frozen(255, 185, 178), Theme.FontUi, FontWeights.SemiBold);
        var s = Theme.Txt("Oculta sin pausar", 9.5, Theme.Muted); s.HorizontalAlignment = HorizontalAlignment.Center;
        content.Children.Add(ic); content.Children.Add(row); row.Children.Add(blackLabel); content.Children.Add(s);
        var b = new Button {
            Content = content, Width = 138, Height = 62, Background = Theme.RedSoft, BorderBrush = Theme.RedBorder,
            BorderThickness = new Thickness(1), Padding = new Thickness(6), Cursor = Cursors.Hand,
            Template = Theme.ButtonTemplate(Theme.Frozen(48, 22, 22), 12), ToolTip = "Oculta la imagen sin pausar ni silenciar"
        };
        b.Tag = "black";
        AutomationProperties.SetName(b, "Negro");
        return b;
    }
    Button BuildTransportStop() {
        var content = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
        var ic = Theme.Icon(IconStop, 18, Theme.Text2); ic.HorizontalAlignment = HorizontalAlignment.Center;
        var t = Theme.Txt("Detener salidas", 12.5, Theme.Text2, Theme.FontUi, FontWeights.SemiBold); t.HorizontalAlignment = HorizontalAlignment.Center; t.Margin = new Thickness(0, 3, 0, 0);
        var s = Theme.Txt("Cierra el montaje", 9.5, Theme.Muted); s.HorizontalAlignment = HorizontalAlignment.Center;
        content.Children.Add(ic); content.Children.Add(t); content.Children.Add(s);
        var b = new Button {
            Content = content, Width = 148, Height = 62, Background = Theme.Transparent, BorderBrush = Theme.Line,
            BorderThickness = new Thickness(1), Padding = new Thickness(6), Cursor = Cursors.Hand,
            Template = Theme.ButtonTemplate(Theme.Frozen(30, 42, 56), 12), ToolTip = "Cierra las salidas y detiene el montaje"
        };
        AutomationProperties.SetName(b, "Detener salidas");
        return b;
    }

    Border BuildOpOutputCard(string title, string metaDefault, bool side, out Border accent, out TextBlock meta, out ChipView chip) {
        var card = new Border {
            Background = Theme.Frozen(15, 22, 31), BorderBrush = Theme.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(13), Padding = new Thickness(10, 9, 11, 9)
        };
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        accent = new Border { Width = 3, CornerRadius = new CornerRadius(2), Background = side ? Theme.Violet : Theme.Aqua, Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Stretch };
        grid.Children.Add(accent);
        var icBox = new Border { Width = 34, Height = 34, CornerRadius = new CornerRadius(9), Background = Theme.Surface3, BorderBrush = Theme.Line, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 10, 0) };
        var ic = Theme.Icon(IconMonitor, 17, side ? Theme.Violet : Theme.Aqua); ic.HorizontalAlignment = HorizontalAlignment.Center; ic.VerticalAlignment = VerticalAlignment.Center; icBox.Child = ic;
        grid.Children.Add(icBox); Grid.SetColumn(icBox, 1);
        var copy = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        copy.Children.Add(Theme.Txt(title, 12.5, Theme.Text, Theme.FontUi, FontWeights.SemiBold));
        meta = Theme.Txt(metaDefault, 10, Theme.Muted); meta.TextTrimming = TextTrimming.CharacterEllipsis;
        copy.Children.Add(meta);
        grid.Children.Add(copy); Grid.SetColumn(copy, 2);
        chip = new ChipView(); chip.Muted("Sin archivo");
        grid.Children.Add(chip.Box); Grid.SetColumn(chip.Box, 3);
        card.Child = grid;
        return card;
    }
    TextBlock blackLabel;

    bool IsLocalMp4(string input) {
        if (string.IsNullOrEmpty(input)) return false;
        var p = input.Trim();
        if (p.Length < 3 || !char.IsLetter(p[0]) || p[1] != ':' || p[2] != '\\' ||
                !IoPath.GetExtension(p).Equals(".mp4", StringComparison.OrdinalIgnoreCase) || !File.Exists(p)) return false;
        return true;
    }
    bool SubEnded() {
        return Ready && subtitlesDuration > 0 && duration > 0 && subtitlesDuration < duration - 0.05 && Current >= subtitlesDuration - 0.001;
    }

    void PreviewState(bool sub, out string label, out int tone) {
        tone = 0;
        if (clock == null) {
            if (failure == UiFailure.File || failure == UiFailure.Setup || failure == UiFailure.Disconnected) { label = "Sin señal"; tone = 3; }
            else if (failure == UiFailure.OutputClosed) { label = "Salida cerrada"; tone = 2; }
            else { label = "Sin archivo"; tone = 0; }
            return;
        }
        if (!Ready) { label = "Cargando…"; tone = 2; return; }
        if (sub && SubEnded()) { label = "Subtítulos finalizados"; tone = 2; return; }
        if (atEnd) { label = "Finalizado"; tone = 2; return; }
        if (running && isBlack) { label = "Solo vista previa"; tone = 2; return; }
        if (running) { label = "Reproduciendo"; tone = 1; return; }
        if (!uiStarted) { label = "Preparado"; tone = 1; return; }
        label = "En pausa"; tone = 2;
    }
    void OutputState(int index, out string label, out int tone, out string flag) {
        bool subOutput = index > 0;
        if (clock == null) {
            if (failure == UiFailure.Disconnected && index == 2) { label = "Desconectada"; tone = 3; flag = "DESCONECTADA"; }
            else if (failure == UiFailure.File) { label = "Sin señal"; tone = 3; flag = "ERROR"; }
            else if (failure == UiFailure.Setup) { label = "Sin señal"; tone = 3; flag = "REVISAR"; }
            else if (failure == UiFailure.OutputClosed) { label = "Cerrada"; tone = 2; flag = "CERRADA"; }
            else if (failure == UiFailure.Disconnected) { label = "Cerrada"; tone = 3; flag = "DESCONECTADA"; }
            else { label = "Sin archivo"; tone = 0; flag = "SIN ARCHIVO"; }
            return;
        }
        if (!Ready) { label = "Preparando"; tone = 2; flag = "PREPARANDO"; return; }
        if (index >= outputs.Count) {
            tone = 0; flag = "NO ABIERTA";
            label = previewSession ? "No abierta en ensayo" : "No abierta";
            return;
        }
        if (subOutput && SubEnded()) { label = "Subtítulos finalizados"; tone = 2; flag = "FINALIZADO"; return; }
        if (atEnd) { label = "Finalizado"; tone = 2; flag = "FIN"; return; }
        if (isBlack) {
            tone = 2; flag = "EN NEGRO";
            label = running ? "En negro · reproduciendo" : (uiStarted ? "En negro · en pausa" : "Preparada · en negro");
            return;
        }
        if (running) { label = "Reproduciendo"; tone = 1; flag = "EN VIVO"; return; }
        label = uiStarted ? "En pausa" : "Lista · en negro"; tone = 2; flag = "EN PAUSA";
    }
    void ApplyTone(ChipView chip, string text, int tone) {
        if (tone == 1) chip.Aqua(text);
        else if (tone == 2) chip.Amber(text);
        else if (tone == 3) chip.Red(text);
        else if (tone == 4) chip.Violet(text);
        else chip.Muted(text);
    }
    Brush ToneBrush(int tone) {
        if (tone == 1) return Theme.Aqua;
        if (tone == 2) return Theme.Amber;
        if (tone == 3) return Theme.Red;
        if (tone == 4) return Theme.Violet;
        return Theme.LineStrong;
    }
    void SetCheck(CheckView row, int state, string detail) {
        if (row == null) return;
        row.Detail.Text = detail;
        if (state == 1) {
            row.Icon.Data = Geometry.Parse(IconCheck); row.Icon.Stroke = Theme.Aqua; row.Icon.StrokeThickness = 2.4;
            row.IconBox.Background = Theme.AquaSoft; row.IconBox.BorderBrush = Theme.AquaBorder;
            row.Title.Foreground = Theme.Text2;
        } else if (state == 2) {
            row.Icon.Data = Geometry.Parse("M5 12 H19"); row.Icon.Stroke = Theme.Amber; row.Icon.StrokeThickness = 2.2;
            row.IconBox.Background = Theme.AmberSoft; row.IconBox.BorderBrush = Theme.AmberBorder;
            row.Title.Foreground = Theme.Text2;
        } else if (state == 3) {
            row.Icon.Data = Geometry.Parse("M12 6 V13 M12 17 V17.2"); row.Icon.Stroke = Theme.Red; row.Icon.StrokeThickness = 2.4;
            row.IconBox.Background = Theme.RedSoft; row.IconBox.BorderBrush = Theme.RedBorder;
            row.Title.Foreground = Theme.Text2;
        } else {
            row.Icon.Data = Geometry.Parse("M5 12 H19"); row.Icon.Stroke = Theme.Muted; row.Icon.StrokeThickness = 2;
            row.IconBox.Background = Theme.Surface3; row.IconBox.BorderBrush = Theme.Line;
            row.Title.Foreground = Theme.Muted;
        }
    }
    void SetFlowStep(TextBlock label, Border dot, bool done) {
        if (label == null || dot == null) return;
        label.Foreground = done ? Theme.Text2 : Theme.Muted;
        dot.Background = done ? Theme.AquaSoft : Theme.Surface3;
        dot.BorderBrush = done ? Theme.AquaBorder : Theme.Line;
        var num = dot.Child as TextBlock;
        if (num != null) num.Foreground = done ? Theme.Aqua : Theme.Muted;
    }
    void SetPrepTile(Border tile, TextBlock flag, TextBlock state, string flagText, string stateText, int tone) {
        if (tile == null) return;
        flag.Text = flagText;
        flag.Foreground = tone == 0 ? Theme.Muted : ToneBrush(tone);
        state.Text = stateText;
        tile.BorderBrush = tone == 0 ? Theme.Line : (tone == 1 ? Theme.AquaBorder : tone == 2 ? Theme.AmberBorder : Theme.RedBorder);
        tile.Background = tone == 3 ? Theme.Frozen(23, 9, 7) : Theme.Frozen(3, 5, 7);
    }
    void StyleBand(int tone, string title, string msg) {
        opBand.Background = tone == 1 ? Theme.AquaSoft : tone == 2 ? Theme.AmberSoft : tone == 3 ? Theme.RedSoft : Theme.Surface;
        opBand.BorderBrush = tone == 1 ? Theme.AquaBorder : tone == 2 ? Theme.AmberBorder : tone == 3 ? Theme.RedBorder : Theme.Line;
        bandTitle.Foreground = tone == 1 ? Theme.AquaStrong : tone == 2 ? Theme.Frozen(255, 215, 157) : tone == 3 ? Theme.Frozen(255, 181, 174) : Theme.Text2;
        bandTitle.Text = title;
        bandMsg.Text = msg ?? "";
    }

    void UpdateVisualState() {
        if (!uiReady || prepView == null) return;
        if (running) uiStarted = true;
        UpdateModeTabs();
        UpdatePrepVisuals();
        UpdateOperationVisuals();
        UpdateSelectionPills();
    }
    void UpdateSelectionPills() { }

    void UpdatePrepVisuals() {
        bool bgValid = IsLocalMp4(background.Text);
        bool subValid = IsLocalMp4(subtitles.Text);
        bool filesOk = bgValid && subValid;
        bool busy = clock != null;
        bool ready = Ready;

        UpdateFileCard(true, bgCard, bgName, bgMeta, bgNote, bgChip, bgChoose, background, bgValid, ready);
        UpdateFileCard(false, subCard, subName, subMeta, subNote, subChip, subChoose, subtitles, subValid, ready);
        if (muteToggle != null) muteToggle.IsChecked = mute.IsChecked == true;

        UpdateScreenRow(rowCenter, center, centerMeta, centerChip, centerBtn, "Elija pantalla · principal reservada", "Asignada", 1, filesOk, busy);
        UpdateScreenRow(rowSide1, side1, side1Meta, side1Chip, side1Btn, "Elija pantalla lateral", "Asignada", 1, filesOk, busy);
        UpdateScreenRow(rowSide2, side2, side2Meta, side2Chip, side2Btn, "Opcional · misma señal que Lateral 1", "Compartida", 2, filesOk, busy);

        int assigned = (center.SelectedIndex > 0 ? 1 : 0) + (side1.SelectedIndex > 0 ? 1 : 0) + (side2.SelectedIndex > 0 ? 1 : 0);
        bool screensOk = false;
        try {
            int ci = center.SelectedIndex, s1 = side1.SelectedIndex, s2 = side2.SelectedIndex;
            screensOk = ci > 0 && s1 > 0 && ci != s1 && (s2 == 0 || (s2 != ci && s2 != s1));
            if (screensOk && screens != null) {
                if (screens[ci - 1].Primary || screens[s1 - 1].Primary || (s2 > 0 && screens[s2 - 1].Primary)) screensOk = false;
            }
        } catch { screensOk = false; }

        // Alerta y nota de estado
        bool hasError = failure != UiFailure.None;
        prepAlert.Visibility = hasError ? Visibility.Visible : Visibility.Collapsed;
        if (hasError) prepAlertText.Text = !string.IsNullOrEmpty(failureMessage) ? failureMessage : status.Text;
        prepStatusNote.Text = string.IsNullOrEmpty(status.Text) ? "" : status.Text;
        prepStatusNote.Visibility = string.IsNullOrEmpty(status.Text) ? Visibility.Collapsed : Visibility.Visible;

        // Checklist
        if (bgValid && subValid) SetCheck(chkFiles, 1, ready ? "Fondo y subtítulos abiertos." : "Ambos archivos locales son válidos.");
        else if (!string.IsNullOrEmpty(background.Text) || !string.IsNullOrEmpty(subtitles.Text)) SetCheck(chkFiles, 3, "Elija un MP4 local válido para fondos y subtítulos.");
        else SetCheck(chkFiles, 0, "El fondo y los subtítulos se abren sin errores.");
        if (screensOk) SetCheck(chkScreens, 1, "Centro y lateral asignados sin usar la pantalla principal.");
        else if (busy && previewSession) SetCheck(chkScreens, 2, "Ensayo en ventanas activo, sin pantallas físicas.");
        else SetCheck(chkScreens, filesOk ? 2 : 0, "Compruebe el orden con «Identificar pantallas».");
        if (ready) {
            if (Math.Abs(duration - subtitlesDuration) < 0.25) SetCheck(chkDuration, 1, "Fondo y subtítulos: " + Stamp(duration) + " cada uno.");
            else SetCheck(chkDuration, 2, "Fondo " + Stamp(duration) + " · Subtítulos " + Stamp(subtitlesDuration) + ". Verifique la alineación.");
        } else SetCheck(chkDuration, 0, "Se comprueba al preparar.");
        if (hasError) SetCheck(chkBlack, 3, status.Text);
        else SetCheck(chkBlack, 2, "Use «Probar en ventanas» antes de abrir los proyectores.");

        // Pasos del pie
        SetFlowStep(flowFiles, flowDotFiles, filesOk || busy);
        SetFlowStep(flowScreens, flowDotScreens, screensOk || (busy && previewSession));
        SetFlowStep(flowRun, flowDotRun, ready);
        if (ready) prepSummary.Text = "2 videos · " + outputs.Count + " salidas · 1 pista de audio";
        else prepSummary.Text = (bgValid ? 1 : 0) + (subValid ? 1 : 0) + " de 2 videos · " + assigned + " de 3 pantallas · 1 pista de audio";

        // Salidas vista previa de Preparación
        string l0, l1, l2, f0, f1, f2; int t0, t1, t2;
        OutputState(0, out l0, out t0, out f0); OutputState(1, out l1, out t1, out f1); OutputState(2, out l2, out t2, out f2);
        SetPrepTile(tileCenter, tileFlagCenter, tileStateCenter, f0, l0, t0);
        SetPrepTile(tileSide1, tileFlagSide1, tileStateSide1, f1, l1, t1);
        SetPrepTile(tileSide2, tileFlagSide2, tileStateSide2, f2, l2, t2);
        if (hasError) outputsSummaryChip.Red("Montaje detenido");
        else if (busy && !ready) outputsSummaryChip.Amber("Preparando salidas");
        else if (ready) outputsSummaryChip.Amber(isBlack ? outputs.Count + " salidas · en negro" : outputs.Count + " salidas · activas");
        else outputsSummaryChip.Muted("Sin salidas activas");

        // Botones de Preparación
        prepararBtn.IsEnabled = filesOk;
        probarBtn.IsEnabled = filesOk;
        guardarBtn.IsEnabled = true;

        // Píldora de cabecera
        if (failure == UiFailure.Disconnected) prepPill.Red("Salida desconectada");
        else if (failure == UiFailure.Setup) prepPill.Red("Revisar preparación");
        else if (failure == UiFailure.File) prepPill.Red("Error de archivo");
        else if (failure == UiFailure.OutputClosed) prepPill.Amber("Salida cerrada");
        else if (ready) prepPill.Aqua("Montaje preparado");
        else if (busy) prepPill.Amber("Preparando videos");
        else if (filesOk) prepPill.Amber(screensOk ? "Listo para preparar" : "Videos cargados");
        else prepPill.Amber("Esperando archivos");
    }

    void UpdateFileCard(bool main, Border card, TextBlock name, TextBlock meta, TextBlock note, ChipView chip, Button choose, TextBox field, bool valid, bool ready) {
        string raw = (field.Text ?? "").Trim();
        bool empty = raw.Length == 0;
        if (empty) {
            name.Text = main ? "Arrastre el video de fondos" : "Arrastre el video de subtítulos";
            meta.Text = main ? "MP4 H.264 local · o pulse Elegir MP4" : "Un solo video para ambos laterales";
            note.Text = "Aún no hay archivo";
            chip.Clear();
            card.BorderBrush = Theme.LineStrong; card.Background = Theme.Frozen(8, 12, 17);
            name.Foreground = Theme.Muted;
            ((TextBlock)choose.Content).Text = "Elegir";
        } else if (!valid) {
            name.Text = IoPath.GetFileName(raw);
            meta.Text = "Archivo no válido o inexistente";
            note.Text = "Seleccione un MP4 local";
            chip.Red("Revisar");
            card.BorderBrush = Theme.RedBorder; card.Background = Theme.Frozen(28, 15, 15);
            name.Foreground = Theme.Text;
            ((TextBlock)choose.Content).Text = "Cambiar";
        } else {
            name.Text = IoPath.GetFileName(raw);
            if (ready) {
                if (main && bg != null && bg.NaturalVideoWidth > 0)
                    meta.Text = "MP4 · " + bg.NaturalVideoWidth + "×" + bg.NaturalVideoHeight + " · " + Stamp(duration);
                else if (!main && sub != null && sub.NaturalVideoWidth > 0)
                    meta.Text = "MP4 · " + sub.NaturalVideoWidth + "×" + sub.NaturalVideoHeight + " · " + Stamp(subtitlesDuration);
                else meta.Text = "MP4 local verificado";
            } else meta.Text = "MP4 local verificado";
            note.Text = main ? "Archivo local verificado" : "Un reproductor para dos laterales";
            chip.Aqua("Listo");
            card.BorderBrush = Theme.Frozen(51, 71, 90); card.Background = Theme.Frozen(18, 27, 38);
            name.Foreground = Theme.Text;
            ((TextBlock)choose.Content).Text = "Cambiar";
        }
    }

    void UpdateScreenRow(Border row, ComboBox combo, TextBlock meta, ChipView chip, Button picker, string emptyMeta, string assignedLabel, int role, bool filesOk, bool busy) {
        if (combo.SelectedIndex > 0 && combo.SelectedItem != null) {
            string item = Convert.ToString(combo.SelectedItem);
            meta.Text = "Pantalla " + item;
            if (role == 2) chip.Violet("Compartida"); else chip.Aqua(assignedLabel);
            row.BorderBrush = Theme.Frozen(51, 71, 90);
            row.Background = Theme.Frozen(14, 21, 30);
        } else {
            meta.Text = emptyMeta;
            if (filesOk) chip.Amber("Sin asignar"); else chip.Muted("Sin asignar");
            row.BorderBrush = Theme.Line; row.Background = Theme.Frozen(8, 12, 17);
        }
        if (failure == UiFailure.Disconnected) { row.BorderBrush = Theme.RedBorder; }
        picker.IsEnabled = !busy;
    }

    void UpdateOperationVisuals() {
        bool clockExists = clock != null;
        bool ready = Ready;
        bool subEnded = SubEnded();
        double cur = clockExists ? Current : 0;
        UpdateTimeText(cur);

        // Franja de estado
        if (!clockExists) {
            if (failure == UiFailure.Disconnected) StyleBand(3, "SALIDA DESCONECTADA · MONTAJE DETENIDO", !string.IsNullOrEmpty(failureMessage) ? failureMessage : "Se desconectó una salida. Vuelva a identificar las pantallas.");
            else if (failure == UiFailure.Setup) StyleBand(3, "REVISAR PREPARACIÓN · MONTAJE DETENIDO", !string.IsNullOrEmpty(failureMessage) ? failureMessage : "Ajuste los archivos y las pantallas en Preparación.");
            else if (failure == UiFailure.File) StyleBand(3, "ERROR DE ARCHIVO · MONTAJE DETENIDO", !string.IsNullOrEmpty(failureMessage) ? failureMessage : "Revise el archivo o pruebe MP4 H.264.");
            else if (failure == UiFailure.OutputClosed) StyleBand(2, "SALIDA CERRADA · MONTAJE DETENIDO", !string.IsNullOrEmpty(failureMessage) ? failureMessage : "Se cerró una salida; el montaje se detuvo.");
            else StyleBand(0, "SIN MONTAJE", string.IsNullOrEmpty(status.Text) ? "Cargue el video de fondos y el de subtítulos en Preparación para habilitar el transporte." : status.Text);
        } else if (!ready) {
            StyleBand(2, "PREPARANDO VIDEOS", string.IsNullOrEmpty(status.Text) ? "Esperando a que ambos reproductores abran los archivos." : status.Text);
        } else if (running && !isBlack) {
            StyleBand(1, "REPRODUCIENDO · UN SOLO RELOJ", "Ambos videos avanzan juntos. Una pista de audio desde fondos; subtítulos sin sonido hacia ambos laterales.");
        } else if (running && isBlack) {
            StyleBand(2, "NEGRO ACTIVO · REPRODUCCIÓN EN CURSO", "Las salidas están ocultas sin pausar ni silenciar. Reproducir/Reanudar también las vuelve a mostrar; o pulse «Quitar negro».");
        } else if (atEnd) {
            StyleBand(2, "FIN DEL VIDEO DE FONDOS", string.IsNullOrEmpty(status.Text) ? "Terminó el video de fondos." : status.Text);
        } else if (isBlack) {
            if (!uiStarted) StyleBand(2, "PREPARADO · SALIDAS EN NEGRO", "Pulse Reproducir para iniciar ambos videos con un solo reloj. Reproducir desactiva Negro y revela las salidas.");
            else StyleBand(2, "EN PAUSA · SALIDAS EN NEGRO", "Ambos videos detenidos. ±1 min actualiza las dos ventanas y las vistas previas sin reanudar. Reproducir/Reanudar revela las salidas.");
        } else if (!uiStarted) {
            StyleBand(1, "PREPARADO · AMBOS VIDEOS LISTOS", "Pulse Reproducir para iniciar ambos videos con un solo reloj.");
        } else {
            StyleBand(2, "EN PAUSA · SALTO SINCRONIZADO DISPONIBLE", "Ambos videos detenidos. ±1 min actualiza las dos ventanas y las vistas previas sin reanudar.");
        }
        goPrepBtn.Visibility = (clockExists && ready && failure == UiFailure.None) ? Visibility.Collapsed : Visibility.Visible;
        bandAudioMeta.Text = "Audio: fondo " + (mute.IsChecked == true ? "silenciado" : "activo") + " · 1 pista";

        // Píldora de Operación
        if (!clockExists) {
            if (failure == UiFailure.Disconnected) opPill.Red("Salida desconectada");
            else if (failure == UiFailure.Setup) opPill.Red("Revisar preparación");
            else if (failure == UiFailure.File) opPill.Red("Error de archivo");
            else if (failure == UiFailure.OutputClosed) opPill.Amber("Salida cerrada");
            else opPill.Muted("Sin archivos");
        } else if (!ready) opPill.Amber("Preparando videos");
        else if (running && isBlack) opPill.Amber("Negro activo");
        else if (running) opPill.Aqua("En vivo · reproduciendo");
        else if (atEnd) opPill.Amber("Fin del video");
        else if (!uiStarted) opPill.Aqua("Preparado");
        else if (isBlack) opPill.Amber("Negro activo");
        else opPill.Amber("En pausa");

        // Chips de cabecera del transporte
        if (!clockExists) { chipBg.Muted("Fondos · sin archivo"); chipSub.Muted("Subtítulos ×2 · sin archivo"); }
        else if (!ready) { chipBg.Amber("Fondos · preparando"); chipSub.Amber("Subtítulos ×2 · preparando"); }
        else {
            if (subEnded) chipSub.Amber("Subtítulos finalizados");
            else if (isBlack) chipSub.Amber("Subtítulos ×2 · oculto");
            else if (running) chipSub.Violet("Subtítulos ×2 · en vivo");
            else chipSub.Amber("Subtítulos ×2 · en pausa");
            if (atEnd) chipBg.Amber("Fondos · finalizado");
            else if (isBlack) chipBg.Amber("Fondos · oculto");
            else if (running) chipBg.Aqua("Fondos · en vivo");
            else if (!uiStarted) chipBg.Aqua("Fondos · listo");
            else chipBg.Amber("Fondos · en pausa");
        }

        // Previews
        bool empty = !clockExists;
        bool loading = clockExists && !ready;
        pvBgEmpty.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
        pvSubEmpty.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
        pvBgLoading.Visibility = loading ? Visibility.Visible : Visibility.Collapsed;
        pvSubLoading.Visibility = loading ? Visibility.Visible : Visibility.Collapsed;
        pvSubEnded.Visibility = (ready && subEnded) ? Visibility.Visible : Visibility.Collapsed;
        pvBgFlag.Visibility = (ready && isBlack) ? Visibility.Visible : Visibility.Collapsed;
        pvSubFlag.Visibility = (ready && isBlack) ? Visibility.Visible : Visibility.Collapsed;
        if (!clockExists) {
            string et = "Sin archivo", ed = "Cargue un MP4 en Preparación";
            if (failure == UiFailure.Disconnected) { et = "Salida desconectada"; ed = "Vuelva a identificar y preparar"; }
            else if (failure == UiFailure.Setup) { et = "Revisar preparación"; ed = "Ajuste archivos o pantallas"; }
            else if (failure == UiFailure.File) { et = "Error de archivo"; ed = "Revise el MP4 y vuelva a preparar"; }
            else if (failure == UiFailure.OutputClosed) { et = "Salida cerrada"; ed = "Vuelva a preparar el montaje"; }
            pvBgEmptyTitle.Text = et; pvBgEmptyText.Text = ed; pvSubEmptyTitle.Text = et; pvSubEmptyText.Text = ed;
        }
        string pvBgLabel, pvSubLabel; int pvBgTone, pvSubTone;
        PreviewState(false, out pvBgLabel, out pvBgTone);
        PreviewState(true, out pvSubLabel, out pvSubTone);
        ApplyTone(pvBgChip, pvBgLabel, pvBgTone);
        ApplyTone(pvSubChip, pvSubLabel, pvSubTone);
        if (clockExists && atEnd) {
            previewNote.Visibility = Visibility.Visible;
            previewNote.Background = Theme.AmberSoft; previewNote.BorderBrush = Theme.AmberBorder;
            previewNoteText.Foreground = Theme.Frozen(255, 227, 184);
            previewNoteText.Text = "FIN DEL VIDEO DE FONDOS · las salidas quedan en negro. Use Inicio o retroceda para volver a mostrarlas.";
        } else if (clockExists && isBlack) {
            previewNote.Visibility = Visibility.Visible;
            previewNote.Background = Theme.AmberSoft; previewNote.BorderBrush = Theme.AmberBorder;
            previewNoteText.Foreground = Theme.Frozen(255, 227, 184);
            previewNoteText.Text = !uiStarted
                ? "SALIDAS EN NEGRO HASTA REPRODUCIR · las vistas previas locales ya están disponibles para el operador. Reproducir revela las salidas."
                : "SALIDAS FÍSICAS EN NEGRO · ocultas en los proyectores. Las vistas previas locales siguen visibles para el operador. Reproducir/Reanudar también revela las salidas.";
        } else if (failure != UiFailure.None) {
            previewNote.Visibility = Visibility.Visible;
            previewNote.Background = Theme.RedSoft; previewNote.BorderBrush = Theme.RedBorder;
            previewNoteText.Foreground = Theme.Frozen(255, 201, 195);
            previewNoteText.Text = "Sin vista previa: " + (!string.IsNullOrEmpty(failureMessage) ? failureMessage : "salidas cerradas.");
        } else if (loading) {
            previewNote.Visibility = Visibility.Visible;
            previewNote.Background = Theme.AmberSoft; previewNote.BorderBrush = Theme.AmberBorder;
            previewNoteText.Foreground = Theme.Frozen(255, 227, 184);
            previewNoteText.Text = "Cargando ambos videos en el reproductor local…";
        } else previewNote.Visibility = Visibility.Collapsed;

        // Botones del transporte
        bool showPause = running;
        play.Visibility = showPause ? Visibility.Collapsed : Visibility.Visible;
        pause.Visibility = showPause ? Visibility.Visible : Visibility.Collapsed;
        blackVisual.IsEnabled = ready;
        stopBtn.IsEnabled = clockExists;
        if (ready && isBlack) {
            blackVisual.Background = Theme.BlackActiveBrush; blackVisual.BorderBrush = Theme.Frozen(255, 176, 168);
            blackLabel.Text = "Quitar negro"; blackLabel.Foreground = Theme.Frozen(42, 8, 5);
            blackVisual.ToolTip = "Quitar negro (Reproducir/Reanudar también revela las salidas)";
            AutomationProperties.SetName(blackVisual, "Quitar negro");
        } else {
            blackVisual.Background = Theme.RedSoft; blackVisual.BorderBrush = Theme.RedBorder;
            blackLabel.Text = "Negro"; blackLabel.Foreground = Theme.Frozen(255, 185, 178);
            blackVisual.ToolTip = "Oculta la imagen sin pausar ni silenciar";
            AutomationProperties.SetName(blackVisual, "Negro");
        }

        // Tarjetas de salidas inferiores
        string centerMeta = previewSession ? "Ensayo en ventanas · salida 1 de 2" : ScreenLabel(center, " · una pista de audio", "Sin pantalla asignada");
        string side1Meta = previewSession ? "Ensayo en ventanas · salida 2 de 2" : ScreenLabel(side1, " · sin audio", "Sin pantalla asignada");
        string side2Meta = previewSession ? "No abierta en ensayo" : ScreenLabel(side2, " · misma señal que Lateral 1", "Opcional · sin asignar");
        outMetaCenter.Text = centerMeta; outMetaSide1.Text = side1Meta; outMetaSide2.Text = side2Meta;
        string lc, ls1, ls2, fc, fs1, fs2; int tc, ts1, ts2;
        OutputState(0, out lc, out tc, out fc); OutputState(1, out ls1, out ts1, out fs1); OutputState(2, out ls2, out ts2, out fs2);
        ApplyTone(outChipCenter, lc, tc); ApplyTone(outChipSide1, ls1, ts1); ApplyTone(outChipSide2, ls2, ts2);
        outAccentCenter.Background = tc == 3 ? Theme.Red : (tc == 0 ? Theme.LineStrong : Theme.Aqua);
        outAccentSide1.Background = ts1 == 3 ? Theme.Red : (ts1 == 0 ? Theme.LineStrong : Theme.Violet);
        outAccentSide2.Background = ts2 == 3 ? Theme.Red : (ts2 == 0 ? Theme.LineStrong : Theme.Violet);
        StyleOutputCard(outCardCenter, tc); StyleOutputCard(outCardSide1, ts1); StyleOutputCard(outCardSide2, ts2);
    }

    string ScreenLabel(ComboBox combo, string suffix, string fallback) {
        if (combo != null && combo.SelectedIndex > 0 && combo.SelectedItem != null) {
            return "Pantalla " + Convert.ToString(combo.SelectedItem) + suffix;
        }
        return fallback;
    }
    void StyleOutputCard(Border card, int tone) {
        if (card == null) return;
        card.BorderBrush = tone == 3 ? Theme.RedBorder : Theme.Line;
        card.Background = tone == 3 ? Theme.Frozen(32, 14, 14) : Theme.Frozen(15, 22, 31);
    }

    void ApplyLayout() {
        if (headerBar == null) return;
        bool c = ActualWidth > 0 && (ActualWidth < 1330 || ActualHeight < 780);
        compact = c;
        headerBar.Height = c ? 64 : 72;
        headerBar.Padding = new Thickness(c ? 18 : 24, 0, c ? 18 : 24, 0);
        brandLogo.Width = c ? 40 : 44; brandLogo.Height = c ? 40 : 44;
        prepModeSub.Visibility = c ? Visibility.Collapsed : Visibility.Visible;
        opModeSub.Visibility = c ? Visibility.Collapsed : Visibility.Visible;
        prepModeBtn.MinHeight = c ? 40 : 46; opModeBtn.MinHeight = c ? 40 : 46;
        foreach (var sub in prepSecSubs) sub.Visibility = c ? Visibility.Collapsed : Visibility.Visible;
        prepMainGrid.Margin = new Thickness(c ? 16 : 22, c ? 10 : 16, c ? 16 : 22, c ? 8 : 14);
        foreach (var card in prepCards) card.Padding = c ? new Thickness(12, 10, 12, 12) : new Thickness(16, 12, 16, 14);
        prepFooter.Padding = new Thickness(c ? 16 : 24, c ? 7 : 10, c ? 16 : 24, c ? 7 : 10);
        prepSummary.Visibility = c ? Visibility.Collapsed : Visibility.Visible;
        foreach (var b in prepFootButtons) b.MinHeight = c ? 38 : 42;

        previewColDef.Width = new GridLength(c ? 256 : 308);
        previewsPanel.Padding = new Thickness(c ? 8 : 14);
        previewsHeadGrid.Margin = new Thickness(0, 0, 0, c ? 4 : 8);
        previewSubText.Visibility = c ? Visibility.Collapsed : Visibility.Visible;
        previewNote.Padding = new Thickness(c ? 7 : 8, c ? 4 : 6, c ? 7 : 8, c ? 4 : 6);
        previewNoteText.FontSize = c ? 9.5 : 10.5;
        previewNote.Margin = new Thickness(0, 0, 0, c ? 6 : 8);
        pvBgScreen.Height = c ? 100 : 153; pvSubScreen.Height = c ? 100 : 153;
        pvBgCard.Margin = new Thickness(0, 0, 0, c ? 6 : 10);
        pvBgFootSmall.FontSize = c ? 9 : 9.5; pvSubFootSmall.FontSize = c ? 9 : 9.5;
        transportCard.Padding = c ? new Thickness(14, 12, 14, 14) : new Thickness(18, 18, 18, 20);
        transportCard.Margin = new Thickness(c ? 12 : 14, 0, 0, 0);
        timeMain.FontSize = c ? 84 : 104; timeHours.FontSize = c ? 32 : 38;
        timeClockSep.FontSize = c ? 36 : 42; timeTotal.FontSize = c ? 18 : 20;
        controlsPanel.Margin = new Thickness(0, c ? 8 : 12, 0, 0);
        restart.Width = c ? 48 : 54; restart.Height = c ? 56 : 62;
        back.Width = c ? 102 : 118; forward.Width = c ? 102 : 118; back.Height = c ? 56 : 62; forward.Height = c ? 56 : 62;
        play.Width = c ? 178 : 204; pause.Width = c ? 178 : 204; play.Height = c ? 60 : 70; pause.Height = c ? 60 : 70;
        blackVisual.Width = c ? 126 : 138; blackVisual.Height = c ? 56 : 62;
        stopBtn.Width = c ? 136 : 148; stopBtn.Height = c ? 56 : 62;
        hintText.FontSize = c ? 9.5 : 10.5; hintText.Margin = new Thickness(0, c ? 7 : 10, 0, 0);
        rootGrid.Margin = new Thickness(0);
    }
}
