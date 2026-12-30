using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Generation;

public interface IEbxTypesGenerator : IEngineInterface
{
    public Game ParseGame(string p_GameName, EngineType p_Engine);

    public void ParseEbx(string p_Name, IMountedObject p_EbxVariant);
}