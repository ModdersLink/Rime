using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Rendering.Composition;
using Silk.NET.Vulkan;

namespace RimeLib.UI.Rendering.Vulkan;

/// <summary>
/// Presents Vulkan frames on a <see cref="CompositionDrawingSurface"/>. It cycles through
/// <see cref="SharedImage"/>s, reusing one only once the compositor no longer reads it, and replaces
/// them when the size changes. Mirrors Avalonia's internal SwapchainBase.
/// </summary>
public sealed class VulkanSwapchain(VulkanContext p_Context, ICompositionGpuInterop p_Interop,
    CompositionDrawingSurface p_Surface) : IAsyncDisposable
{
    private readonly List<SharedImage> m_Images = [];

    /// <summary>
    /// Renders one frame: <paramref name="p_Record"/> records its commands into the given command buffer.
    /// </summary>
    public void Render(PixelSize p_Size, Action<CommandBuffer, RenderTarget> p_Record)
    {
        var s_Image = TakeReusableImage(p_Size) ?? new SharedImage(p_Context, p_Interop, p_Surface, p_Size);

        var s_CommandBuffer = s_Image.Begin();
        p_Record(s_CommandBuffer, s_Image.Target);
        s_Image.Present();

        m_Images.Add(s_Image);
    }

    private SharedImage? TakeReusableImage(PixelSize p_Size)
    {
        SharedImage? s_Found = null;
        var s_ReadyCount = 0;

        for (var i = m_Images.Count - 1; i >= 0; i--)
        {
            var s_Image = m_Images[i];
            var s_Ready = s_Image.LastPresent is null || s_Image.LastPresent.Status == TaskStatus.RanToCompletion;
            var s_Broken = s_Image.LastPresent?.IsFaulted == true;

            if (s_Broken || (s_Ready && s_Image.Size != p_Size))
            {
                m_Images.RemoveAt(i);
                _ = s_Image.DisposeAsync();
                continue;
            }

            if (s_Ready)
            {
                s_Found ??= s_Image;
                s_ReadyCount++;
            }
        }

        // Keep at least one other frame of this size in flight; reusing the only one stalls the UI thread.
        if (s_ReadyCount < 2 || s_Found is null)
            return null;

        m_Images.Remove(s_Found);
        return s_Found;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var s_Image in m_Images)
            await s_Image.DisposeAsync();

        m_Images.Clear();
    }
}
