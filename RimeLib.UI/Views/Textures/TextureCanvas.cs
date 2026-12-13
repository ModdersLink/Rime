using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace RimeLib.UI.Views.Textures;

/// <summary>
/// Shows a bitmap with zoom and pan, over a checkerboard (seen through transparent texels), with a
/// texel grid at high zoom. Wheel zooms about the cursor; left or middle drag pans. Reports the
/// texel under the cursor in <see cref="HoverTexel"/>.
/// </summary>
public sealed class TextureCanvas : Control
{
    public static readonly StyledProperty<Bitmap?> SourceProperty =
        AvaloniaProperty.Register<TextureCanvas, Bitmap?>(nameof(Source));

    /// <summary>Screen pixels per texel.</summary>
    public static readonly StyledProperty<double> ZoomProperty =
        AvaloniaProperty.Register<TextureCanvas, double>(nameof(Zoom), 1, defaultBindingMode: BindingMode.TwoWay);

    public static readonly DirectProperty<TextureCanvas, PixelPoint?> HoverTexelProperty =
        AvaloniaProperty.RegisterDirect<TextureCanvas, PixelPoint?>(nameof(HoverTexel), p_Canvas => p_Canvas.HoverTexel,
            defaultBindingMode: BindingMode.OneWayToSource);

    public const double MinZoom = 1.0 / 64;
    public const double MaxZoom = 256;

    // Where texel (0, 0)'s top-left corner is, in control coordinates.
    private Point m_Origin;
    private bool m_NeedsFit = true;
    private Point? m_DragFrom;
    private PixelPoint? m_HoverTexel;
    private Point? m_Pointer;
    private readonly ImageBrush m_Checker = CreateChecker();

    static TextureCanvas()
    {
        AffectsRender<TextureCanvas>(SourceProperty, ZoomProperty);
        ClipToBoundsProperty.OverrideDefaultValue<TextureCanvas>(true);
        FocusableProperty.OverrideDefaultValue<TextureCanvas>(true);
    }

    public Bitmap? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public double Zoom
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    public PixelPoint? HoverTexel
    {
        get => m_HoverTexel;
        private set => SetAndRaise(HoverTexelProperty, ref m_HoverTexel, value);
    }

    /// <summary>Zooms so the whole bitmap fits (never above 1:1 for big ones), centred.</summary>
    public void Fit()
    {
        if (Source is not { } s_Source || Bounds.Width <= 0 || Bounds.Height <= 0)
        {
            m_NeedsFit = true;
            return;
        }

        var s_Size = s_Source.PixelSize;
        var s_Zoom = System.Math.Min((Bounds.Width - 16) / s_Size.Width, (Bounds.Height - 16) / s_Size.Height);
        // Small textures fit up to a whole zoom step so their texels stay square.
        s_Zoom = s_Zoom >= 1 ? System.Math.Floor(s_Zoom) : s_Zoom;
        SetZoom(System.Math.Clamp(s_Zoom, MinZoom, MaxZoom), null);
        Centre();
        m_NeedsFit = false;
    }

    /// <summary>One texel per screen pixel, keeping the centre where it is.</summary>
    public void ActualSize() => SetZoom(1, new Point(Bounds.Width / 2, Bounds.Height / 2));

    private void Centre()
    {
        if (Source is not { } s_Source)
            return;
        m_Origin = new Point((Bounds.Width - s_Source.PixelSize.Width * Zoom) / 2, (Bounds.Height - s_Source.PixelSize.Height * Zoom) / 2);
        InvalidateVisual();
    }

    /// <summary>Sets the zoom, keeping the point under <paramref name="p_About"/> (control coordinates) fixed.</summary>
    private void SetZoom(double p_Zoom, Point? p_About)
    {
        var s_Old = Zoom;
        p_Zoom = System.Math.Clamp(p_Zoom, MinZoom, MaxZoom);
        if (p_About is { } s_About)
            m_Origin = s_About - (s_About - m_Origin) * (p_Zoom / s_Old);
        Zoom = p_Zoom;
        UpdateHover();
        InvalidateVisual();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs p_Change)
    {
        base.OnPropertyChanged(p_Change);

        if (p_Change.Property == SourceProperty)
        {
            var s_Old = p_Change.GetOldValue<Bitmap?>();
            var s_New = p_Change.GetNewValue<Bitmap?>();
            if (s_New is null)
                return;

            if (s_Old is null || m_NeedsFit)
            {
                Fit();
            }
            else if (s_Old.PixelSize != s_New.PixelSize)
            {
                // Another mip level: keep the apparent size, so switching levels compares them in place.
                var s_Centre = new Point(Bounds.Width / 2, Bounds.Height / 2);
                var s_Ratio = (double)s_Old.PixelSize.Width / s_New.PixelSize.Width;
                SetZoom(Zoom * s_Ratio, s_Centre);
            }

            UpdateHover();
        }
    }

    protected override void OnSizeChanged(SizeChangedEventArgs p_Args)
    {
        base.OnSizeChanged(p_Args);
        if (m_NeedsFit)
            Fit();
        else
            m_Origin += new Vector((p_Args.NewSize.Width - p_Args.PreviousSize.Width) / 2, (p_Args.NewSize.Height - p_Args.PreviousSize.Height) / 2);
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs p_Args)
    {
        base.OnPointerWheelChanged(p_Args);
        SetZoom(Zoom * System.Math.Pow(1.25, p_Args.Delta.Y), p_Args.GetPosition(this));
        p_Args.Handled = true;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs p_Args)
    {
        base.OnPointerPressed(p_Args);
        var s_Point = p_Args.GetCurrentPoint(this);
        if (s_Point.Properties.IsLeftButtonPressed || s_Point.Properties.IsMiddleButtonPressed)
        {
            if (p_Args.ClickCount == 2)
            {
                Fit();
            }
            else
            {
                m_DragFrom = s_Point.Position;
                p_Args.Pointer.Capture(this);
            }

            Focus();
            p_Args.Handled = true;
        }
    }

    protected override void OnPointerMoved(PointerEventArgs p_Args)
    {
        base.OnPointerMoved(p_Args);
        var s_Position = p_Args.GetPosition(this);
        if (m_DragFrom is { } s_From)
        {
            m_Origin += s_Position - s_From;
            m_DragFrom = s_Position;
            InvalidateVisual();
        }

        m_Pointer = s_Position;
        UpdateHover();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs p_Args)
    {
        base.OnPointerReleased(p_Args);
        if (m_DragFrom is not null)
        {
            m_DragFrom = null;
            p_Args.Pointer.Capture(null);
        }
    }

    protected override void OnPointerExited(PointerEventArgs p_Args)
    {
        base.OnPointerExited(p_Args);
        m_Pointer = null;
        UpdateHover();
    }

    protected override void OnKeyDown(KeyEventArgs p_Args)
    {
        base.OnKeyDown(p_Args);
        switch (p_Args.Key)
        {
            case Key.F:
                Fit();
                break;
            case Key.D1 or Key.NumPad1:
                ActualSize();
                break;
            default:
                return;
        }

        p_Args.Handled = true;
    }

    private void UpdateHover()
    {
        if (m_Pointer is not { } s_Pointer || Source is not { } s_Source)
        {
            HoverTexel = null;
            return;
        }

        var s_X = (int)System.Math.Floor((s_Pointer.X - m_Origin.X) / Zoom);
        var s_Y = (int)System.Math.Floor((s_Pointer.Y - m_Origin.Y) / Zoom);
        HoverTexel = s_X >= 0 && s_Y >= 0 && s_X < s_Source.PixelSize.Width && s_Y < s_Source.PixelSize.Height
            ? new PixelPoint(s_X, s_Y)
            : null;
    }

    public override void Render(DrawingContext p_Context)
    {
        p_Context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
        if (Source is not { } s_Source)
            return;

        var s_Size = s_Source.PixelSize;
        var s_Rect = new Rect(m_Origin, new Size(s_Size.Width * Zoom, s_Size.Height * Zoom));

        // The checker stays a fixed size on screen, so it reads as "behind" the texture at every zoom.
        p_Context.FillRectangle(m_Checker, s_Rect);

        // Texels are crisp squares when magnified, filtered when minified.
        var s_Mode = Zoom >= 1 ? BitmapInterpolationMode.None : BitmapInterpolationMode.HighQuality;
        using (p_Context.PushRenderOptions(new RenderOptions { BitmapInterpolationMode = s_Mode }))
            p_Context.DrawImage(s_Source, new Rect(0, 0, s_Size.Width, s_Size.Height), s_Rect);

        if (Zoom >= 12)
            DrawTexelGrid(p_Context, s_Rect, s_Size);

        p_Context.DrawRectangle(new Pen(new SolidColorBrush(Color.FromArgb(96, 128, 128, 128))), s_Rect);
    }

    /// <summary>Lines between texels, only over the visible part.</summary>
    private void DrawTexelGrid(DrawingContext p_Context, Rect p_Rect, PixelSize p_Size)
    {
        var s_Pen = new Pen(new SolidColorBrush(Color.FromArgb(48, 128, 128, 128)));
        var s_Visible = p_Rect.Intersect(new Rect(Bounds.Size));
        if (s_Visible.Width <= 0 || s_Visible.Height <= 0)
            return;

        var s_FirstX = System.Math.Max(1, (int)System.Math.Ceiling((s_Visible.Left - m_Origin.X) / Zoom));
        var s_LastX = System.Math.Min(p_Size.Width - 1, (int)System.Math.Floor((s_Visible.Right - m_Origin.X) / Zoom));
        for (var x = s_FirstX; x <= s_LastX; ++x)
        {
            var s_X = System.Math.Round(m_Origin.X + x * Zoom) + 0.5;
            p_Context.DrawLine(s_Pen, new Point(s_X, s_Visible.Top), new Point(s_X, s_Visible.Bottom));
        }

        var s_FirstY = System.Math.Max(1, (int)System.Math.Ceiling((s_Visible.Top - m_Origin.Y) / Zoom));
        var s_LastY = System.Math.Min(p_Size.Height - 1, (int)System.Math.Floor((s_Visible.Bottom - m_Origin.Y) / Zoom));
        for (var y = s_FirstY; y <= s_LastY; ++y)
        {
            var s_Y = System.Math.Round(m_Origin.Y + y * Zoom) + 0.5;
            p_Context.DrawLine(s_Pen, new Point(s_Visible.Left, s_Y), new Point(s_Visible.Right, s_Y));
        }
    }

    /// <summary>A tiled 16x16-pixel checkerboard of two greys.</summary>
    private static ImageBrush CreateChecker()
    {
        const int c_Cell = 8;
        var s_Bitmap = new WriteableBitmap(new PixelSize(c_Cell * 2, c_Cell * 2), new Vector(96, 96), PixelFormats.Bgra8888, AlphaFormat.Premul);
        using (var s_Frame = s_Bitmap.Lock())
        {
            var s_Pixels = new byte[s_Frame.RowBytes * c_Cell * 2];
            for (var y = 0; y < c_Cell * 2; ++y)
            for (var x = 0; x < c_Cell * 2; ++x)
            {
                var s_Grey = (byte)((x / c_Cell + y / c_Cell) % 2 == 0 ? 0x66 : 0x99);
                var s_Index = y * s_Frame.RowBytes + x * 4;
                s_Pixels[s_Index] = s_Pixels[s_Index + 1] = s_Pixels[s_Index + 2] = s_Grey;
                s_Pixels[s_Index + 3] = 255;
            }

            System.Runtime.InteropServices.Marshal.Copy(s_Pixels, 0, s_Frame.Address, s_Pixels.Length);
        }

        return new ImageBrush(s_Bitmap)
        {
            TileMode = TileMode.Tile,
            Stretch = Stretch.None,
            AlignmentX = AlignmentX.Left,
            AlignmentY = AlignmentY.Top,
            DestinationRect = new RelativeRect(0, 0, c_Cell * 2, c_Cell * 2, RelativeUnit.Absolute),
        };
    }
}
