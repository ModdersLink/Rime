using RimeLib.Content.Mounting;

namespace RimeLib.Serialization.Generation;

public interface IEbxTypesGenerator : IEngineInterface
{
    public Game? ParseGame(string p_GameName);

    public void ParseEbx(string p_Name, IMountedObject p_EbxVariant);
}