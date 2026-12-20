namespace RimeShaderEditor.Graph;

/// <summary>What the palette's emblem nodes need of the shader editor's emblem slot: the sizes of its constants.</summary>
public static class EmblemSlot
{
    /// <summary>The name every projected slot's frame constant carries, without the compiler's external_ prefix: EmblemF0, EmblemF1…</summary>
    public const string FramePrefix = "EmblemF";

    /// <summary>A projected square as constants: (centre, reach), (x axis, the normal's sign), (y axis, 0) — three registers.</summary>
    public const int FrameRegisters = 3;

    /// <summary>The most squares a projected slot holds on one weapon mesh (their constants sit after the layers, within the 64).</summary>
    public const int ProjectedSquares = 4;
}
