using RimeLib.IO;

namespace RimeLib.Serialization.Types;

/// <summary>
/// What every generated interface extends: a game's struct or data container. Implemented by the
/// <see cref="EbxSerializable"/> every game class derives from, so the Frostbite 2.0 <c>Serialize</c> can
/// write a struct it holds through its interface.
/// </summary>
public interface IEbxSerializable
{
    void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter);
}
