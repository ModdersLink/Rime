using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace RimeLib.Editor.Engine;

/// <summary>How a viewport draws meshes.</summary>
public enum RenderMode
{
    /// <summary>Every mesh in its vertex colour (grey), shaded by a light at the camera.</summary>
    Unlit,

    /// <summary>Each material's diffuse texture, shaded by a light at the camera.</summary>
    Flat,

    /// <summary>Diffuse with its alpha cut out, and the normal map, shaded by a light at the camera.</summary>
    Textured,

    /// <summary>Lit by the level's lights. Not implemented yet.</summary>
    Lit,
}

/// <summary>What a mesh part is drawn with. Either texture may be missing; the part is then grey or unbumped.</summary>
public sealed record MeshMaterial(string Name, MeshTexture? Diffuse, MeshTexture? Normal);

/// <summary>How texels are stored on the GPU: as 8-bit RGBA, or in a block-compressed format the GPU samples itself.</summary>
public enum MeshTextureFormat
{
    Rgba8,
    Bc1,
    Bc2,
    Bc3,
    Bc4,
    Bc5,
    Bc7,
}

/// <summary>Where a normal map keeps its X and Y; Z is rebuilt from them.</summary>
public enum NormalEncoding
{
    /// <summary>X in red, Y in green (BC5, BC1 and plain RGB maps).</summary>
    RedGreen,

    /// <summary>X in alpha, Y in green ("DXT5nm").</summary>
    AlphaGreen,
}

/// <summary>
/// A texture's texels ready to upload: its mip levels, largest first, each packed tightly in <see cref="Format"/>.
/// </summary>
public sealed record MeshTextureImage(MeshTextureFormat Format, int Width, int Height, IReadOnlyList<byte[]> Mips)
{
    /// <summary>Whether its alpha says something (it's cut out at 0.5 in the Textured mode).</summary>
    public bool HasAlpha { get; init; }

    public NormalEncoding NormalEncoding { get; init; }
}

public enum MeshTextureState
{
    NotLoaded,
    Loading,
    Loaded,
    Failed,
}

/// <summary>
/// A game texture, read only when a viewport first draws it in a mode that shows textures (see
/// <see cref="RequestLoad"/>). Shared by every material that uses it, through a <see cref="MeshTextureLibrary"/>.
/// </summary>
public sealed class MeshTexture
{
    private readonly MeshTextureLibrary m_Library;

    internal MeshTexture(MeshTextureLibrary p_Library, string p_Name)
    {
        m_Library = p_Library;
        Name = p_Name;
    }

    /// <summary>The texture resource's name.</summary>
    public string Name { get; }

    public MeshTextureState State { get; private set; }

    /// <summary>The texels, once loaded.</summary>
    public MeshTextureImage? Image { get; private set; }

    /// <summary>Why it couldn't be loaded.</summary>
    public string? Error { get; private set; }

    /// <summary>Whether its alpha is cut out (in the Textured mode); known once loaded, kept after <see cref="Unload"/>.</summary>
    public bool HasAlpha { get; private set; }

    /// <summary>Where it keeps a normal's X and Y, if it's a normal map; known once loaded, kept after <see cref="Unload"/>.</summary>
    public NormalEncoding NormalEncoding { get; private set; }

    /// <summary>
    /// Starts reading it in the background, once; call on the thread that draws. When it's done, the image is set
    /// on that thread and the library's <see cref="MeshTextureLibrary.Loaded"/> is raised there.
    /// </summary>
    public void RequestLoad()
    {
        if (State != MeshTextureState.NotLoaded)
            return;

        State = MeshTextureState.Loading;
        m_Library.Load(this);
    }

    /// <summary>
    /// Drops the texels once the renderer has its own copy; a later <see cref="RequestLoad"/> reads them again
    /// (if the renderer freed its copy).
    /// </summary>
    public void Unload()
    {
        if (State != MeshTextureState.Loaded)
            return;
        Image = null;
        State = MeshTextureState.NotLoaded;
    }

    /// <summary>
    /// Marks it as unusable (the renderer couldn't upload it), raising the library's
    /// <see cref="MeshTextureLibrary.Failed"/>; call on the thread that draws.
    /// </summary>
    public void Fail(string p_Reason)
    {
        if (State == MeshTextureState.Failed)
            return;
        Image = null;
        Error = p_Reason;
        State = MeshTextureState.Failed;
        m_Library.RaiseFailed(this);
    }

    internal void Complete(MeshTextureImage? p_Image, string? p_Error)
    {
        Image = p_Image;
        if (p_Image is not null)
        {
            HasAlpha = p_Image.HasAlpha;
            NormalEncoding = p_Image.NormalEncoding;
        }

        Error = p_Error ?? (p_Image is null ? "No texels." : null);
        State = p_Image is null ? MeshTextureState.Failed : MeshTextureState.Loaded;
    }
}

/// <summary>
/// The textures of one scene (a level), one <see cref="MeshTexture"/> per name, read in the background
/// with at most a few at a time. Create it on the thread that draws: loads finish there.
/// </summary>
public sealed class MeshTextureLibrary(Func<string, CancellationToken, MeshTextureImage?> p_Read)
{
    private readonly SynchronizationContext? m_Context = SynchronizationContext.Current;

    private readonly Dictionary<string, MeshTexture> m_Textures = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim m_Gate = new(4);
    private readonly CancellationTokenSource m_Cancel = new();

    /// <summary>A texture finished loading (or failed), on the thread that asked for it.</summary>
    public event EventHandler<MeshTexture>? Loaded;

    /// <summary>
    /// A texture couldn't be read or uploaded (its <see cref="MeshTexture.Error"/> says why), on the thread that
    /// asked for it; raised before <see cref="Loaded"/>.
    /// </summary>
    public event EventHandler<MeshTexture>? Failed;

    internal void RaiseFailed(MeshTexture p_Texture) => Failed?.Invoke(this, p_Texture);

    public MeshTexture Get(string p_Name)
    {
        lock (m_Textures)
        {
            if (!m_Textures.TryGetValue(p_Name, out var s_Texture))
                m_Textures[p_Name] = s_Texture = new MeshTexture(this, p_Name);
            return s_Texture;
        }
    }

    /// <summary>Stops loads that haven't finished; their textures stay unloaded.</summary>
    public void Cancel() => m_Cancel.Cancel();

    internal void Load(MeshTexture p_Texture)
    {
        var s_Context = m_Context ?? SynchronizationContext.Current;
        var s_Cancel = m_Cancel.Token;
        _ = Task.Run(async () =>
        {
            MeshTextureImage? s_Image = null;
            string? s_Error = null;
            try
            {
                await m_Gate.WaitAsync(s_Cancel);
                try
                {
                    s_Image = p_Read(p_Texture.Name, s_Cancel);
                }
                finally
                {
                    m_Gate.Release();
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception s_Ex)
            {
                s_Error = s_Ex.Message;
            }

            void Finish()
            {
                if (s_Cancel.IsCancellationRequested)
                    return;
                p_Texture.Complete(s_Image, s_Error);
                if (p_Texture.State == MeshTextureState.Failed)
                    RaiseFailed(p_Texture);
                Loaded?.Invoke(this, p_Texture);
            }

            if (s_Context is null)
                Finish();
            else
                s_Context.Post(_ => Finish(), null);
        }, s_Cancel);
    }
}
