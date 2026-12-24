using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Markup;
using System.Windows.Automation;

static class Theme {
    public static readonly SolidColorBrush Canvas = Frozen(10, 14, 19);
    public static readonly SolidColorBrush Surface = Frozen(18, 26, 35);
    public static readonly SolidColorBrush Surface2 = Frozen(23, 33, 44);
    public static readonly SolidColorBrush Surface3 = Frozen(30, 42, 56);
    public static readonly SolidColorBrush Line = Frozen(38, 52, 68);
    public static readonly SolidColorBrush LineStrong = Frozen(58, 77, 96);
    public static readonly SolidColorBrush Text = Frozen(244, 241, 232);
    public static readonly SolidColorBrush Text2 = Frozen(200, 210, 219);
    public static readonly SolidColorBrush Muted = Frozen(141, 155, 168);
    public static readonly SolidColorBrush Aqua = Frozen(97, 224, 199);
    public static readonly SolidColorBrush AquaStrong = Frozen(147, 243, 224);
    public static readonly SolidColorBrush AquaInk = Frozen(6, 32, 25);
    public static readonly SolidColorBrush Amber = Frozen(242, 182, 94);
    public static readonly SolidColorBrush Red = Frozen(255, 111, 98);
    public static readonly SolidColorBrush Violet = Frozen(179, 166, 255);
    public static readonly SolidColorBrush DarkText = Frozen(7, 18, 24);
    public static readonly SolidColorBrush White = Brushes.White;
    public static readonly SolidColorBrush Transparent = Brushes.Transparent;
    public static readonly SolidColorBrush BlackOverlay = Frozen(3, 5, 7);

    public static readonly SolidColorBrush AquaSoft = FrozenAlpha(28, 97, 224, 199);
    public static readonly SolidColorBrush AquaBorder = FrozenAlpha(90, 97, 224, 199);
    public static readonly SolidColorBrush AmberSoft = FrozenAlpha(30, 242, 182, 94);
    public static readonly SolidColorBrush AmberBorder = FrozenAlpha(92, 242, 182, 94);
    public static readonly SolidColorBrush RedSoft = FrozenAlpha(30, 255, 111, 98);
    public static readonly SolidColorBrush RedBorder = FrozenAlpha(105, 255, 111, 98);
    public static readonly SolidColorBrush VioletSoft = FrozenAlpha(24, 179, 166, 255);
    public static readonly SolidColorBrush VioletBorder = FrozenAlpha(80, 179, 166, 255);
    public static readonly SolidColorBrush ButtonHover = Frozen(34, 49, 66);

    public static readonly LinearGradientBrush CardBrush = CardGradient();
    public static readonly LinearGradientBrush TransportBrush = TransportGradient();
    public static readonly LinearGradientBrush PreviewBrush = PreviewGradient();
    public static readonly LinearGradientBrush PrimaryBrush = PrimaryGradient();
    public static readonly LinearGradientBrush PrimaryHoverBrush = PrimaryHoverGradient();
    public static readonly LinearGradientBrush BlackActiveBrush = BlackActiveGradient();

    public static readonly FontFamily FontUi = new FontFamily("Segoe UI Variable Text, Segoe UI");
    public static readonly FontFamily FontDisplay = new FontFamily("Bahnschrift, Segoe UI Semibold, Segoe UI");
    public static readonly FontFamily FontMono = new FontFamily("Cascadia Mono, Consolas, Courier New");

    public static SolidColorBrush Frozen(byte r, byte g, byte b) {
        var b2 = new SolidColorBrush(Color.FromRgb(r, g, b));
        b2.Freeze();
        return b2;
    }
    static SolidColorBrush FrozenAlpha(byte a, byte r, byte g, byte b) {
        var b2 = new SolidColorBrush(Color.FromArgb(a, r, g, b));
        b2.Freeze();
        return b2;
    }
    static LinearGradientBrush CardGradient() {
        var g = new LinearGradientBrush(Color.FromRgb(23, 33, 45), Color.FromRgb(15, 22, 31), 90);
        g.Freeze(); return g;
    }
    static LinearGradientBrush TransportGradient() {
        var g = new LinearGradientBrush();
        g.StartPoint = new Point(0, 0); g.EndPoint = new Point(0, 1);
        g.GradientStops.Add(new GradientStop(Color.FromRgb(19, 29, 40), 0));
        g.GradientStops.Add(new GradientStop(Color.FromRgb(14, 22, 31), 0.58));
        g.GradientStops.Add(new GradientStop(Color.FromRgb(11, 18, 25), 1));
        g.Freeze(); return g;
    }
    static LinearGradientBrush PreviewGradient() {
        var g = new LinearGradientBrush(Color.FromRgb(17, 27, 37), Color.FromRgb(12, 19, 27), 90);
        g.Freeze(); return g;
    }
    static LinearGradientBrush PrimaryGradient() {
        var g = new LinearGradientBrush(Color.FromRgb(139, 242, 224), Color.FromRgb(83, 215, 191), 90);
        g.Freeze(); return g;
    }
    static LinearGradientBrush PrimaryHoverGradient() {
        var g = new LinearGradientBrush(Color.FromRgb(165, 248, 233), Color.FromRgb(108, 229, 208), 90);
        g.Freeze(); return g;
    }
    static LinearGradientBrush BlackActiveGradient() {
        var g = new LinearGradientBrush(Color.FromRgb(255, 127, 115), Color.FromRgb(232, 90, 77), 90);
        g.Freeze(); return g;
    }

    public static TextBlock Txt(string text, double size, Brush color) {
        return new TextBlock { Text = text, FontSize = size, Foreground = color, FontFamily = FontUi };
    }
    public static TextBlock Txt(string text, double size, Brush color, FontFamily font, FontWeight weight) {
        return new TextBlock { Text = text, FontSize = size, Foreground = color, FontFamily = font, FontWeight = weight };
    }
    public static TextBlock Mono(string text, double size, Brush color) {
        return new TextBlock { Text = text, FontSize = size, Foreground = color, FontFamily = FontMono };
    }
    public static Border Box(UIElement child, Brush bg, Brush border, double radius, Thickness pad) {
        return new Border {
            Child = child, Background = bg, BorderBrush = border, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(radius), Padding = pad, SnapsToDevicePixels = true
        };
    }
    public static Border Card(UIElement child, Thickness margin, Thickness padding) {
        var b = new Border {
            Child = child, Background = CardBrush, BorderBrush = Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(16), Padding = padding, Margin = margin, SnapsToDevicePixels = true
        };
        return b;
    }
    public static Path Icon(string data, double size, Brush stroke) {
        return Icon(data, size, stroke, 1.8, false);
    }
    public static Path Icon(string data, double size, Brush stroke, double thickness, bool filled) {
        var p = new Path {
            Data = Geometry.Parse(data), Width = size, Height = size, Stretch = Stretch.Uniform,
            Stroke = filled ? null : stroke, StrokeThickness = thickness, Fill = filled ? stroke : null,
            StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            SnapsToDevicePixels = true
        };
        return p;
    }

    public static ControlTemplate ButtonTemplate(Brush hover, double radius) {
        var face = new FrameworkElementFactory(typeof(Border), "Face");
        face.SetValue(Border.CornerRadiusProperty, new CornerRadius(radius));
        face.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        face.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
        face.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
        face.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
        face.SetValue(UIElement.SnapsToDevicePixelsProperty, true);
        var cp = new FrameworkElementFactory(typeof(ContentPresenter));
        cp.SetValue(ContentPresenter.ContentProperty, new TemplateBindingExtension(ContentControl.ContentProperty));
        cp.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        cp.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        face.AppendChild(cp);
        var tpl = new ControlTemplate(typeof(Button)) { VisualTree = face };
        var hoverTrigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        hoverTrigger.Setters.Add(new Setter(Border.BackgroundProperty, hover, "Face"));
        tpl.Triggers.Add(hoverTrigger);
        var press = new Trigger { Property = ButtonBase.IsPressedProperty, Value = true };
        press.Setters.Add(new Setter(UIElement.OpacityProperty, 0.86, "Face"));
        tpl.Triggers.Add(press);
        var focus = new Trigger { Property = UIElement.IsKeyboardFocusedProperty, Value = true };
        focus.Setters.Add(new Setter(Border.BorderBrushProperty, Brushes.White, "Face"));
        focus.Setters.Add(new Setter(Border.BorderThicknessProperty, new Thickness(2), "Face"));
        tpl.Triggers.Add(focus);
        var dis = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
        dis.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4, "Face"));
        tpl.Triggers.Add(dis);
        return tpl;
    }

    public static Button MakeButton(string label, string iconData, Brush bg, Brush fg, Brush border, Brush hover, double radius, double minHeight, Thickness padding) {
        var b = new Button {
            Background = bg, Foreground = fg, BorderBrush = border, BorderThickness = new Thickness(1),
            Padding = padding, MinHeight = minHeight, FontFamily = FontUi, FontSize = 13.5, FontWeight = FontWeights.SemiBold,
            Cursor = System.Windows.Input.Cursors.Hand, Template = ButtonTemplate(hover, radius)
        };
        AutomationProperties.SetName(b, label);
        if (iconData != null) {
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            var ic = Icon(iconData, 16, fg, 1.8, false);
            ic.Margin = new Thickness(0, 0, 7, 0);
            ic.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(ic);
            var t = Txt(label, 13.5, fg);
            t.FontWeight = FontWeights.SemiBold;
            t.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(t);
            b.Content = sp;
        } else {
            var t = Txt(label, 13.5, fg);
            t.FontWeight = FontWeights.SemiBold;
            b.Content = t;
        }
        return b;
    }
    public static Button SecondaryButton(string label, string iconData) {
        return MakeButton(label, iconData, Surface2, Text2, LineStrong, ButtonHover, 11, 42, new Thickness(14, 0, 14, 0));
    }
    public static Button PrimaryButton(string label, string iconData) {
        return MakeButton(label, iconData, PrimaryBrush, AquaInk, AquaStrong, PrimaryHoverBrush, 11, 44, new Thickness(18, 0, 18, 0));
    }
    public static Button GhostButton(string label, string iconData) {
        return MakeButton(label, iconData, Transparent, Muted, Line, Surface2, 11, 42, new Thickness(14, 0, 14, 0));
    }

    public static ControlTemplate SwitchTemplate() {
        var track = new FrameworkElementFactory(typeof(Border), "Track");
        track.SetValue(FrameworkElement.WidthProperty, 36.0);
        track.SetValue(FrameworkElement.HeightProperty, 20.0);
        track.SetValue(Border.CornerRadiusProperty, new CornerRadius(999));
        track.SetValue(Border.BackgroundProperty, Frozen(36, 50, 66));
        track.SetValue(Border.BorderBrushProperty, LineStrong);
        track.SetValue(Border.BorderThicknessProperty, new Thickness(1));
        track.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
        var thumb = new FrameworkElementFactory(typeof(Ellipse), "Thumb");
        thumb.SetValue(FrameworkElement.WidthProperty, 14.0);
        thumb.SetValue(FrameworkElement.HeightProperty, 14.0);
        thumb.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
        thumb.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        thumb.SetValue(FrameworkElement.MarginProperty, new Thickness(3, 0, 0, 0));
        thumb.SetValue(Shape.FillProperty, Frozen(184, 197, 208));
        track.AppendChild(thumb);
        var tpl = new ControlTemplate(typeof(ToggleButton)) { VisualTree = track };
        var on = new Trigger { Property = ToggleButton.IsCheckedProperty, Value = true };
        on.Setters.Add(new Setter(Border.BackgroundProperty, AmberSoft, "Track"));
        on.Setters.Add(new Setter(Border.BorderBrushProperty, AmberBorder, "Track"));
        on.Setters.Add(new Setter(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Right, "Thumb"));
        on.Setters.Add(new Setter(FrameworkElement.MarginProperty, new Thickness(0, 0, 3, 0), "Thumb"));
        on.Setters.Add(new Setter(Shape.FillProperty, Amber, "Thumb"));
        tpl.Triggers.Add(on);
        var focus = new Trigger { Property = UIElement.IsKeyboardFocusedProperty, Value = true };
        focus.Setters.Add(new Setter(Border.BorderBrushProperty, Brushes.White, "Track"));
        focus.Setters.Add(new Setter(Border.BorderThicknessProperty, new Thickness(2), "Track"));
        tpl.Triggers.Add(focus);
        var dis = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
        dis.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4, "Track"));
        tpl.Triggers.Add(dis);
        return tpl;
    }

    public static ControlTemplate SliderTemplate() {
        const string xaml = @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'>
  <Grid Height='26'>
    <Track x:Name='PART_Track' VerticalAlignment='Center' Orientation='Horizontal' IsDirectionReversed='False'>
      <Track.DecreaseRepeatButton>
        <RepeatButton Command='{x:Static Slider.DecreaseLarge}' Height='10' Focusable='False' VerticalAlignment='Center'>
          <RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='#61E0C7' CornerRadius='5'/></ControlTemplate></RepeatButton.Template>
        </RepeatButton>
      </Track.DecreaseRepeatButton>
      <Track.Thumb>
        <Thumb Width='20' Height='20' Cursor='Hand'>
          <Thumb.Template><ControlTemplate TargetType='Thumb'><Border Width='20' Height='20' CornerRadius='10' Background='#EAFFF9' BorderBrush='#4BD0BA' BorderThickness='3'/></ControlTemplate></Thumb.Template>
        </Thumb>
      </Track.Thumb>
      <Track.IncreaseRepeatButton>
        <RepeatButton Command='{x:Static Slider.IncreaseLarge}' Height='10' Focusable='False' VerticalAlignment='Center'>
          <RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='#0A1017' BorderBrush='#263647' BorderThickness='1' CornerRadius='5'/></ControlTemplate></RepeatButton.Template>
        </RepeatButton>
      </Track.IncreaseRepeatButton>
    </Track>
  </Grid>
</ControlTemplate>";
        return (ControlTemplate)XamlReader.Parse(xaml);
    }
}

sealed class ChipView {
    public readonly Border Box;
    public readonly TextBlock Label;
    public ChipView() {
        Label = new TextBlock { FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Theme.Muted };
        Box = new Border {
            Child = Label, CornerRadius = new CornerRadius(7), Padding = new Thickness(7, 3, 7, 3),
            BorderThickness = new Thickness(1), BorderBrush = Theme.Line, Background = Theme.Canvas,
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center
        };
    }
    public void Set(string text, Brush fg, Brush border, Brush bg) {
        Label.Text = text ?? "";
        Label.Foreground = fg;
        Box.BorderBrush = border;
        Box.Background = bg;
        Box.Visibility = string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
    }
    public void Aqua(string text) { Set(text, Theme.Aqua, Theme.AquaBorder, Theme.AquaSoft); }
    public void Amber(string text) { Set(text, Theme.Amber, Theme.AmberBorder, Theme.AmberSoft); }
    public void Red(string text) { Set(text, Theme.Red, Theme.RedBorder, Theme.RedSoft); }
    public void Violet(string text) { Set(text, Theme.Violet, Theme.VioletBorder, Theme.VioletSoft); }
    public void Muted(string text) { Set(text, Theme.Muted, Theme.Line, Theme.Canvas); }
    public void Clear() { Set("", Theme.Muted, Theme.Line, Theme.Canvas); }
}

sealed class PillView {
    public readonly Border Box;
    public readonly TextBlock Label;
    readonly Ellipse dot;
    public PillView() {
        dot = new Ellipse { Width = 7, Height = 7, Fill = Theme.Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };
        Label = new TextBlock { FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text2, VerticalAlignment = VerticalAlignment.Center };
        var sp = new StackPanel { Orientation = Orientation.Horizontal };
        sp.Children.Add(dot); sp.Children.Add(Label);
        Box = new Border {
            Child = sp, CornerRadius = new CornerRadius(999), Padding = new Thickness(9, 4, 10, 4),
            BorderThickness = new Thickness(1), BorderBrush = Theme.Line, Background = Theme.Surface2,
            HorizontalAlignment = HorizontalAlignment.Left
        };
    }
    public void Set(string text, Brush fg, Brush border, Brush bg) {
        Label.Text = text; Label.Foreground = fg; dot.Fill = fg;
        Box.BorderBrush = border; Box.Background = bg;
    }
    public void Aqua(string text) { Set(text, Theme.Aqua, Theme.AquaBorder, Theme.AquaSoft); }
    public void Amber(string text) { Set(text, Theme.Amber, Theme.AmberBorder, Theme.AmberSoft); }
    public void Red(string text) { Set(text, Theme.Red, Theme.RedBorder, Theme.RedSoft); }
    public void Muted(string text) { Set(text, Theme.Text2, Theme.Line, Theme.Surface2); }
}
