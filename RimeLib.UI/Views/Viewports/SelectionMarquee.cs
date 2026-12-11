using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace RimeLib.UI.Views.Viewports;

/// <summary>
/// Draws a rectangle selection in progress. It sits over the viewport as a sibling because a control's
/// own drawing is covered by its Vulkan image.
/// </summary>
public sealed class SelectionMarquee : Control
{
    public static readonly StyledProperty<Rect?> AreaProperty =
        AvaloniaProperty.Register<SelectionMarquee, Rect?>(nameof(Area));

    private static readonly IBrush s_Fill = new SolidColorBrush(Color.FromArgb(40, 255, 180, 30));
    private static readonly IPen s_Border = new Pen(new SolidColorBrush(Color.FromRgb(255, 180, 30)));

    static SelectionMarquee()
    {
        AffectsRender<SelectionMarquee>(AreaProperty);
        IsHitTestVisibleProperty.OverrideDefaultValue<SelectionMarquee>(false);
    }

    public Rect? Area
    {
        get => GetValue(AreaProperty);
        set => SetValue(AreaProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        if (Area is { } s_Area)
            context.DrawRectangle(s_Fill, s_Border, s_Area.Deflate(0.5));
    }
}
