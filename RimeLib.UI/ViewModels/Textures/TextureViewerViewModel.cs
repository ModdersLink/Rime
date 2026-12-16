using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.AssetData;
using RimeLib.Editor.Projects;
using RimeLib.Texture.Images;
using RimeLib.UI.ViewModels.Assets;

namespace RimeLib.UI.ViewModels.Textures;

/// <summary>
/// A texture, one surface at a time (mip level, and face, array slice or 3D slice), decoded on the
/// CPU and shown as a bitmap. Channel toggles, alpha blended or ignored, and a value range with
/// exposure for HDR, integer and depth formats. Read-only.
/// </summary>
public sealed partial class TextureViewerViewModel : Document
{
    private DecodedTexels? m_Texels;
    private int m_DecodeVersion;
    private int m_DisplayVersion;
    private CancellationTokenSource? m_DisplayCancel;

    // Set while a new surface resets the range, so the range setters don't each redraw.
    private bool m_ResettingRange;

    public TextureViewerViewModel(ProjectGameEntry p_Game, string p_Name)
    {
        Game = p_Game;
        Name = p_Name;
        Id = $"texture:{p_Game.Game.Alias}:{p_Name}";
        Title = p_Name[(p_Name.LastIndexOf('/') + 1)..] + " (texture)";
        CanClose = true;

        _ = LoadAsync();
    }

    public ProjectGameEntry Game { get; }

    public string Name { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLoaded))]
    public partial TextureData? Texture { get; set; }

    public bool IsLoaded => Texture is not null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReading))]
    public partial bool IsBusy { get; set; } = true;

    /// <summary>Busy with nothing shown yet; redraws of a shown surface don't put up the spinner.</summary>
    public bool IsReading => IsBusy && Bitmap is null && Notice is null;

    [ObservableProperty]
    public partial string? Error { get; set; }

    /// <summary>Why nothing is shown although the texture was read (e.g. its chunk isn't mounted).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReading))]
    public partial string? Notice { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReading))]
    public partial Bitmap? Bitmap { get; set; }

    // ---- What to show ----

    /// <summary>"Face", "Slice" or "Cube face"; empty when the texture has one layer.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLayers))]
    public partial string LayerLabel { get; set; } = "";

    public bool HasLayers => Layers.Count > 1;

    public ObservableCollection<string> Layers { get; } = new();

    [ObservableProperty]
    public partial int SelectedLayer { get; set; } = -1;

    /// <summary>"Mip 0 · 1024 × 1024" per level present in the data.</summary>
    public ObservableCollection<string> Mips { get; } = new();

    [ObservableProperty]
    public partial int SelectedMip { get; set; } = -1;

    /// <summary>The depth slices of the selected 3D level; 1 for other kinds.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDepthSlices), nameof(MaxDepthSlice))]
    public partial int DepthSlices { get; set; } = 1;

    public bool HasDepthSlices => DepthSlices > 1;

    public int MaxDepthSlice => DepthSlices - 1;

    [ObservableProperty]
    public partial int DepthSlice { get; set; }

    // ---- How to show it ----

    [ObservableProperty]
    public partial bool ShowRed { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowGreen { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowBlue { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowAlpha { get; set; } = true;

    [ObservableProperty]
    public partial bool HasGreen { get; set; } = true;

    [ObservableProperty]
    public partial bool HasBlue { get; set; } = true;

    [ObservableProperty]
    public partial bool HasAlpha { get; set; } = true;

    /// <summary>Alpha makes texels transparent over the checkerboard; off, every texel is opaque.</summary>
    [ObservableProperty]
    public partial bool BlendAlpha { get; set; } = true;

    [ObservableProperty]
    public partial double RangeMin { get; set; }

    [ObservableProperty]
    public partial double RangeMax { get; set; } = 1;

    /// <summary>In stops: each one doubles the brightness.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ExposureText))]
    public partial double Exposure { get; set; }

    public string ExposureText => Exposure.ToString("+0.0;-0.0;0.0", CultureInfo.CurrentCulture);

    /// <summary>Whether the format's values need a range (HDR, signed, integer or depth).</summary>
    [ObservableProperty]
    public partial bool HasRange { get; set; }

    // ---- Readouts ----

    [ObservableProperty]
    public partial double Zoom { get; set; } = 1;

    [ObservableProperty]
    public partial PixelPoint? HoverTexel { get; set; }

    [ObservableProperty]
    public partial string HoverText { get; set; } = "";

    public string ZoomText => Zoom.ToString("0.#%", CultureInfo.CurrentCulture);

    public ObservableCollection<string> Summary { get; } = new();

    public ObservableCollection<string> Warnings { get; } = new();

    public bool HasWarnings => Warnings.Count > 0;

    private async Task LoadAsync()
    {
        try
        {
            if (Game.Session is not { IsClosed: false } s_Session)
                throw new InvalidOperationException($"{Game.Game.Name} isn't open.");

            Texture = await s_Session.ReadAsync<TextureData>(Name);
        }
        catch (Exception s_Ex)
        {
            Error = s_Ex.Message;
            IsBusy = false;
            return;
        }

        foreach (var s_Warning in Texture.Warnings)
            Warnings.Add(s_Warning);
        OnPropertyChanged(nameof(HasWarnings));
        FillSummary(Texture);

        var s_Channels = TexelDecoder.ChannelsOf(Texture.Format);
        HasGreen = (s_Channels & TexelChannels.G) != 0;
        HasBlue = (s_Channels & TexelChannels.B) != 0;
        HasAlpha = (s_Channels & TexelChannels.A) != 0;
        HasRange = TexelDecoder.ValueKindOf(Texture.Format) != TexelValueKind.Unorm;

        if (Texture.Layers.Count == 0 || Texture.Layers.All(p_L => p_L.Count == 0))
        {
            Notice = "No texels to show: the texture's data isn't mounted.";
            IsBusy = false;
            return;
        }

        LayerLabel = Texture.Kind switch
        {
            TextureKind.Cube => "Face",
            TextureKind.CubeArray => "Cube face",
            _ => "Slice",
        };
        for (var i = 0; i < Texture.Layers.Count; ++i)
            Layers.Add(LayerName(Texture.Kind, i));
        OnPropertyChanged(nameof(HasLayers));

        SelectedLayer = 0;
    }

    private static readonly string[] s_Faces = ["+X", "−X", "+Y", "−Y", "+Z", "−Z"];

    private static string LayerName(TextureKind p_Kind, int p_Layer) => p_Kind switch
    {
        TextureKind.Cube => s_Faces[p_Layer % 6],
        TextureKind.CubeArray => $"Cube {p_Layer / 6} {s_Faces[p_Layer % 6]}",
        _ => $"Slice {p_Layer}",
    };

    private void FillSummary(TextureData p_Texture)
    {
        var s_Size = p_Texture.Kind == TextureKind.Texture3D
            ? $"{p_Texture.Width} × {p_Texture.Height} × {p_Texture.Depth}"
            : $"{p_Texture.Width} × {p_Texture.Height}";

        Summary.Clear();
        Summary.Add($"{p_Texture.Kind} · {p_Texture.Format} · {p_Texture.Engine}");
        Summary.Add(s_Size + (p_Texture.Layers.Count > 1 ? $" · {p_Texture.Layers.Count} layers" : ""));
        Summary.Add($"{p_Texture.MipCount} mips · full quality loads from mip {p_Texture.MipBaseIndex}");
        Summary.Add($"Streaming group {p_Texture.Group}");
        Summary.Add($"Chunk {p_Texture.Source.ChunkId}");
        Summary.Add($"Texel data {AssetEntry.FormatSize(p_Texture.Source.Data.LongLength)}");
    }

    partial void OnSelectedLayerChanged(int value)
    {
        if (Texture is not { } s_Texture || value < 0 || value >= s_Texture.Layers.Count)
            return;

        // Keep the mip level where the new layer has it.
        var s_Mip = System.Math.Max(SelectedMip, 0);
        Mips.Clear();
        foreach (var s_Surface in s_Texture.Layers[value])
        {
            var s_Size = s_Surface.Depth > 1 ? $"{s_Surface.Width} × {s_Surface.Height} × {s_Surface.Depth}" : $"{s_Surface.Width} × {s_Surface.Height}";
            Mips.Add($"Mip {s_Surface.Mip} · {s_Size}");
        }

        if (Mips.Count == 0)
        {
            Notice = $"{LayerName(s_Texture.Kind, value)} has no texels in the data.";
            Bitmap = null;
            IsBusy = false;
            return;
        }

        var s_Selected = System.Math.Min(s_Mip, Mips.Count - 1);
        if (SelectedMip == s_Selected)
            _ = DecodeAsync();
        else
            SelectedMip = s_Selected;
    }

    partial void OnSelectedMipChanged(int value)
    {
        if (CurrentSurface() is not { } s_Surface)
            return;

        DepthSlices = s_Surface.Depth;
        if (DepthSlice >= s_Surface.Depth)
            DepthSlice = s_Surface.Depth - 1; // decodes through OnDepthSliceChanged
        else
            _ = DecodeAsync();
    }

    partial void OnDepthSliceChanged(int value) => _ = DecodeAsync();

    private TextureSurface? CurrentSurface() =>
        Texture is { } s_Texture && SelectedLayer >= 0 && SelectedLayer < s_Texture.Layers.Count
            && SelectedMip >= 0 && SelectedMip < s_Texture.Layers[SelectedLayer].Count
            ? s_Texture.Layers[SelectedLayer][SelectedMip]
            : null;

    /// <summary>Decodes the selected surface in the background, then shows it.</summary>
    private async Task DecodeAsync()
    {
        if (Texture is not { } s_Texture || CurrentSurface() is not { } s_Surface)
            return;

        var s_Version = ++m_DecodeVersion;
        var s_Slice = System.Math.Clamp(DepthSlice, 0, s_Surface.Depth - 1);
        IsBusy = true;

        DecodedTexels s_Texels;
        try
        {
            s_Texels = await Task.Run(() => TexelDecoder.Decode(s_Texture.Format, s_Surface, s_Slice));
        }
        catch (Exception s_Ex)
        {
            if (s_Version == m_DecodeVersion)
            {
                Notice = $"Couldn't decode this surface: {s_Ex.Message}";
                Bitmap = null;
                IsBusy = false;
            }

            return;
        }

        if (s_Version != m_DecodeVersion)
            return;

        var s_First = m_Texels is null;
        m_Texels = s_Texels;
        Notice = null;

        // Integer and depth ranges depend on the surface's values; others keep what the user set.
        if (s_First || s_Texels.ValueKind is TexelValueKind.Uint or TexelValueKind.Depth)
            ResetRange(TexelDisplay.DefaultRange(s_Texels));

        UpdateHoverText();
        _ = DisplayAsync();
    }

    private void ResetRange((float Min, float Max) p_Range)
    {
        m_ResettingRange = true;
        RangeMin = p_Range.Min;
        RangeMax = p_Range.Max;
        m_ResettingRange = false;
    }

    /// <summary>Sets the range to the values of the shown surface.</summary>
    [RelayCommand]
    private void AutoRange()
    {
        if (m_Texels is null)
            return;
        ResetRange(TexelDisplay.MeasureRange(m_Texels));
        _ = DisplayAsync();
    }

    /// <summary>Back to the format's usual range and no exposure.</summary>
    [RelayCommand]
    private void ResetDisplay()
    {
        if (m_Texels is null)
            return;
        ResetRange(TexelDisplay.DefaultRange(m_Texels));
        Exposure = 0;
        _ = DisplayAsync();
    }

    partial void OnShowRedChanged(bool value) => _ = DisplayAsync();

    partial void OnShowGreenChanged(bool value) => _ = DisplayAsync();

    partial void OnShowBlueChanged(bool value) => _ = DisplayAsync();

    partial void OnShowAlphaChanged(bool value) => _ = DisplayAsync();

    partial void OnBlendAlphaChanged(bool value) => _ = DisplayAsync();

    partial void OnExposureChanged(double value) => _ = DisplayAsync();

    partial void OnRangeMinChanged(double value)
    {
        if (!m_ResettingRange)
            _ = DisplayAsync();
    }

    partial void OnRangeMaxChanged(double value)
    {
        if (!m_ResettingRange)
            _ = DisplayAsync();
    }

    partial void OnZoomChanged(double value) => OnPropertyChanged(nameof(ZoomText));

    partial void OnHoverTexelChanged(PixelPoint? value) => UpdateHoverText();

    /// <summary>Maps the decoded texels to pixels in the background; a newer request cancels an older one.</summary>
    private async Task DisplayAsync()
    {
        if (m_Texels is not { } s_Texels)
            return;

        m_DisplayCancel?.Cancel();
        var s_Cancel = m_DisplayCancel = new CancellationTokenSource();
        var s_Version = ++m_DisplayVersion;
        var s_Options = new TexelDisplayOptions
        {
            Red = ShowRed,
            Green = ShowGreen,
            Blue = ShowBlue,
            Alpha = ShowAlpha,
            AlphaMode = BlendAlpha ? TexelAlphaMode.Blend : TexelAlphaMode.Opaque,
            Min = (float)RangeMin,
            Max = (float)RangeMax,
            Exposure = (float)Exposure,
        };
        IsBusy = true;

        byte[] s_Pixels;
        try
        {
            s_Pixels = await Task.Run(() => TexelDisplay.ToBgra(s_Texels, s_Options, s_Cancel.Token), s_Cancel.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (s_Version != m_DisplayVersion || s_Texels != m_Texels)
            return;

        // The old bitmap isn't disposed here: the renderer may still be drawing it. The GC frees it.
        Bitmap = ToBitmap(s_Pixels, s_Texels.Width, s_Texels.Height);
        IsBusy = false;
    }

    private static WriteableBitmap ToBitmap(byte[] p_Bgra, int p_Width, int p_Height)
    {
        var s_Bitmap = new WriteableBitmap(new PixelSize(p_Width, p_Height), new Vector(96, 96), PixelFormats.Bgra8888, AlphaFormat.Premul);
        using var s_Frame = s_Bitmap.Lock();
        var s_Row = p_Width * 4;
        for (var y = 0; y < p_Height; ++y)
            Marshal.Copy(p_Bgra, y * s_Row, s_Frame.Address + y * s_Frame.RowBytes, s_Row);
        return s_Bitmap;
    }

    private void UpdateHoverText()
    {
        if (HoverTexel is not { } s_Texel || m_Texels is not { } s_Texels || s_Texel.X >= s_Texels.Width || s_Texel.Y >= s_Texels.Height)
        {
            HoverText = "";
            return;
        }

        var s_Text = new System.Text.StringBuilder($"{s_Texel.X}, {s_Texel.Y}");
        string[] s_Names = ["R", "G", "B", "A"];
        for (var c = 0; c < 4; ++c)
        {
            if ((s_Texels.Channels & (TexelChannels)(1 << c)) == 0)
                continue;

            var s_Value = s_Texels.Get(s_Texel.X, s_Texel.Y, c);
            s_Text.Append("   ").Append(s_Names[c]).Append(' ');
            if (s_Texels.ValueKind == TexelValueKind.Uint || (s_Texels.ValueKind == TexelValueKind.Depth && c == 1))
                s_Text.Append(s_Value.ToString("0", CultureInfo.CurrentCulture));
            else if (s_Texels.IsFloat)
                s_Text.Append(s_Value.ToString("0.####", CultureInfo.CurrentCulture));
            else
                s_Text.Append(s_Value.ToString("0.000", CultureInfo.CurrentCulture)).Append($" ({(int)System.Math.Round(s_Value * 255)})");
        }

        HoverText = s_Text.ToString();
    }
}
