using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Shader.Authoring;

/// <summary>
/// A pin of an operation: its key, its type, and for an input the value it takes when nothing is linked to it. The
/// types are float, float2, float3 and float4; floatN, the one width all floatN pins of a node share; and floatA,
/// floatB or floatK, a width the operation gives itself. A float linked to a wider input is broadcast to its width.
/// The default uv0 is texture coordinate set 0.
/// </summary>
public sealed record ExpressionPin(string Key, string Type, string? Default = null);

/// <summary>An operation of a material expression: its key, its palette category, the node fields it reads, and its pins.</summary>
public sealed record ExpressionOperation(string Op, string Category, IReadOnlyList<string> Fields, IReadOnlyList<ExpressionPin> Inputs,
    IReadOnlyList<ExpressionPin> Outputs);

/// <summary>An operation, or an input of one, that the color pass cannot compile yet, and what it lacks.</summary>
public sealed record UnavailableOperation(string Op, string? Input, string Reason);

/// <summary>
/// The operations of a material expression and their pins (<see cref="Operations"/>), and what the color pass cannot do
/// yet (<see cref="Unavailable"/>). <see cref="MaterialExpressionLowering"/> writes an expression as nodes of a pixel
/// program.
/// </summary>
public static class MaterialExpressionSource
{
    /// <summary>The longest texture parameter name in bytes. The engine's binding record holds 32 bytes with the terminator.</summary>
    public const int MaxTextureNameBytes = 31;

    /// <summary>The default of a coordinate input: texture coordinate set 0.</summary>
    public const string FirstSet = "uv0";

    static ExpressionPin In(string p_Key, string p_Type, string? p_Default = null) => new(p_Key, p_Type, p_Default);

    static ExpressionPin Out(string p_Key, string p_Type) => new(p_Key, p_Type);

    static ExpressionOperation Define(string p_Op, string p_Category, string[] p_Fields, ExpressionPin[] p_Inputs, ExpressionPin[] p_Outputs) =>
        new(p_Op, p_Category, p_Fields, p_Inputs, p_Outputs);

    /// <summary>An operation of floatN inputs a and b whose value has their width.</summary>
    static ExpressionOperation Binary(string p_Op, string p_Category) =>
        Define(p_Op, p_Category, [], [In("a", "floatN"), In("b", "floatN")], [Out("value", "floatN")]);

    /// <summary>An operation of the floatN input a whose value has its width.</summary>
    static ExpressionOperation Unary(string p_Op, string p_Category) =>
        Define(p_Op, p_Category, [], [In("a", "floatN")], [Out("value", "floatN")]);

    static readonly ExpressionOperation[] s_Definitions =
    [
        Define("Scalar", "Values", ["value"], [], [Out("value", "float")]),
        Define("Vector", "Values", ["value"], [], [Out("value", "floatK")]),
        Define("Color", "Values", ["value"], [], [Out("value", "float4")]),
        Define("TextureCoordinate", "Coordinates", [], [], [Out("value", "float2")]),

        Binary("Add", "Arithmetic"),
        Binary("Subtract", "Arithmetic"),
        Binary("Multiply", "Arithmetic"),
        Binary("Divide", "Arithmetic"),
        Define("MultiplyAdd", "Arithmetic", [], [In("a", "floatN"), In("b", "floatN"), In("c", "floatN")], [Out("value", "floatN")]),
        Binary("Min", "Arithmetic"),
        Binary("Max", "Arithmetic"),
        Binary("Power", "Arithmetic"),
        Unary("Abs", "Arithmetic"),
        Unary("Negate", "Arithmetic"),
        Unary("OneMinus", "Arithmetic"),
        Unary("Reciprocal", "Arithmetic"),
        Unary("Sqrt", "Arithmetic"),
        Unary("ReciprocalSqrt", "Arithmetic"),
        Unary("Exp2", "Arithmetic"),
        Unary("Log2", "Arithmetic"),
        Unary("Sign", "Arithmetic"),
        Unary("Saturate", "Arithmetic"),
        Define("Clamp", "Arithmetic", [], [In("a", "floatN"), In("min", "floatN", "0.0"), In("max", "floatN", "1.0")], [Out("value", "floatN")]),

        Define("Lerp", "Curves and masks", [], [In("a", "floatN"), In("b", "floatN"), In("alpha", "floatN")], [Out("value", "floatN")]),
        Define("Step", "Curves and masks", [], [In("edge", "floatN"), In("a", "floatN")], [Out("value", "floatN")]),
        Define("SmoothStep", "Curves and masks", [], [In("min", "floatN"), In("max", "floatN"), In("a", "floatN")], [Out("value", "floatN")]),
        Unary("Floor", "Curves and masks"),
        Unary("Ceil", "Curves and masks"),
        Unary("Round", "Curves and masks"),
        Unary("Truncate", "Curves and masks"),
        Unary("Frac", "Curves and masks"),
        Unary("Sine", "Curves and masks"),
        Unary("Cosine", "Curves and masks"),

        Define("Dot", "Vectors", [], [In("a", "floatN"), In("b", "floatN")], [Out("value", "float")]),
        Define("Cross", "Vectors", [], [In("a", "float3"), In("b", "float3")], [Out("value", "float3")]),
        Unary("Normalize", "Vectors"),
        Define("Length", "Vectors", [], [In("a", "floatN")], [Out("value", "float")]),
        Define("Distance", "Vectors", [], [In("a", "floatN"), In("b", "floatN")], [Out("value", "float")]),
        Define("Append", "Vectors", [], [In("a", "floatA"), In("b", "floatB")], [Out("value", "floatK")]),
        Define("Swizzle", "Vectors", ["components"], [In("a", "floatA")], [Out("value", "floatK")]),
        Define("Split", "Vectors", [], [In("a", "floatA")], [Out("x", "float"), Out("y", "float"), Out("z", "float"), Out("w", "float")]),

        Define("ScaleOffset", "Coordinates", [], [In("uv", "float2", FirstSet), In("scale", "float2", "1.0"), In("offset", "float2", "0.0")],
            [Out("value", "float2")]),
        Define("Rotate", "Coordinates", [], [In("uv", "float2", FirstSet), In("center", "float2", "0.5"), In("angle", "float")], [Out("value", "float2")]),

        Define("Sample", "Images and sampling", ["texture"], [In("uv", "float2", FirstSet)],
            [Out("rgba", "float4"), Out("rgb", "float3"), Out("r", "float"), Out("g", "float"), Out("b", "float"), Out("a", "float")]),

        Define("Custom", "Composition", ["code"], [In("color", "float4"), In("uv", "float2", FirstSet)], [Out("value", "float4")]),
        Define("MaterialColor", "Composition", ["code"], [In("uv", "float2", FirstSet)], [Out("value", "float4")]),
        Define("Surface", "Output", [], [In("diffuse", "float3")], [])
    ];

    static readonly Dictionary<string, ExpressionOperation> s_ByOp = s_Definitions.ToDictionary(p_D => p_D.Op);

    /// <summary>The operations a material expression can use, for the palette and the editor's connection checks.</summary>
    public static IReadOnlyList<ExpressionOperation> Operations { get; } = s_Definitions;

    /// <summary>The operation of a key, or null for an unknown one.</summary>
    public static ExpressionOperation? Operation(string? p_Op) => s_ByOp.GetValueOrDefault(p_Op ?? "");

    const string c_FixedSurface = "The color pass gives the template a flat normal map and no specular map, and writes no emissive or coverage.";

    public static IReadOnlyList<UnavailableOperation> Unavailable { get; } =
    [
        new("Parameter", null, "The color pass binds only the slot color (Tint). Named parameters need material constant bindings."),
        new("VertexColor", null, "The color pass does not read vertex color."),
        new("Time", null, "The color pass binds no time constant."),
        new("Surface", "normal", c_FixedSurface),
        new("Surface", "smoothness", c_FixedSurface),
        new("Surface", "specular", c_FixedSurface),
        new("Surface", "emissive", c_FixedSurface),
        new("Surface", "opacity", c_FixedSurface)
    ];
}
