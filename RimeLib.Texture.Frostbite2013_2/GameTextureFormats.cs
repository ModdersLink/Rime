using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Serialization;
using RimeLib.Texture.Images;

namespace RimeLib.Texture.Frostbite2013_2;

/// <summary>
/// The numbers a game's texture headers have for the pixel formats: those of its own TextureFormat, as games of one
/// engine number it differently. Its names are the model's without the prefix and underscores (TextureFormat_ABGR16_SNORM).
/// </summary>
internal sealed class GameTextureFormats
{
    private const string c_Enum = "TextureFormat";

    private static readonly ConcurrentDictionary<Type, GameTextureFormats> s_Games = new();

    private readonly Type m_Enum;
    private readonly Dictionary<uint, TexturePixelFormat> m_ToImage = new();
    private readonly Dictionary<TexturePixelFormat, uint> m_ToGame = new();

    private GameTextureFormats(Type p_Enum)
    {
        m_Enum = p_Enum;
        var s_Formats = Enum.GetValues<TexturePixelFormat>().ToDictionary(p_F => p_F.ToString(), StringComparer.OrdinalIgnoreCase);
        foreach (var s_Value in Enum.GetValues(p_Enum))
        {
            if (!s_Formats.TryGetValue(s_Value.ToString()![(c_Enum.Length + 1)..].Replace("_", ""), out var s_Format))
                continue;

            m_ToImage[Convert.ToUInt32(s_Value)] = s_Format;
            m_ToGame[s_Format] = Convert.ToUInt32(s_Value);
        }
    }

    public static GameTextureFormats Of(IContainerTypeResolver p_Types) => s_Games.GetOrAdd(p_Types.GetType(c_Enum), p_Enum => new GameTextureFormats(p_Enum));

    public IReadOnlyCollection<TexturePixelFormat> All => m_ToGame.Keys;

    public string Name(uint p_Format) => Enum.ToObject(m_Enum, p_Format).ToString()!;

    public TexturePixelFormat ToImage(uint p_Format) => m_ToImage.TryGetValue(p_Format, out var s_Format)
        ? s_Format
        : throw new InvalidDataException($"A texture header of format {Name(p_Format)}, which has no {nameof(TexturePixelFormat)}.");

    public uint ToGame(TexturePixelFormat p_Format) => m_ToGame[p_Format];
}
