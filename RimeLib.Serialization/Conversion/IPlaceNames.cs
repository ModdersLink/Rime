namespace RimeLib.Serialization.Conversion;

/// <summary>What a source engine's game calls the places of its levels, the flags of a mode, which have an id of a text.</summary>
public interface IPlaceNames : IEngineInterface
{
    /// <summary>The English name for a text's id, null for one that is not that of a place.</summary>
    string? Name(string p_Text);
}
