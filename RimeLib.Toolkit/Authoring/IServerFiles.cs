using RimeLib.Frostbite;

namespace RimeLib.Toolkit.Authoring;

public interface IServerFiles : IEngineInterface
{
    void Write(string p_Game, string p_Directory, string? p_Signatures, TextWriter p_Writer);
}
