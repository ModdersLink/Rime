using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.Frostbite;
using RimeLib.Frostbite;

namespace RimeLib.Animation.Frostbite2013_2;

/// <summary>
/// Reads this engine's AnimationSet banks for another engine. Clip data, looping data, the root controller update and
/// the root controller feature become controller records: looping data loops the whole clip it names, and the feature
/// is named without its root prefix. Every other object stays as this engine stores it.
/// </summary>
public class AnimationBankImporter : IAnimationBankImporter
{
    /// <summary>This engine's AntPackagingType_AnimationSet.</summary>
    private const uint c_AnimationSet = 2;

    /// <summary>What this engine's root controller feature adds to the name of the feature it is.</summary>
    private const string c_RootPrefix = "Root_";

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public ImportedAnimationBank Import(byte[] p_Bank)
    {
        var s_Bank = new AnimationSetBank();
        s_Bank.Deserialize(p_Bank);

        if (s_Bank.PackagingType != c_AnimationSet)
            throw new NotSupportedException($"a bank of packaging type {s_Bank.PackagingType} is not an AnimationSet bank");

        var s_Objects = s_Bank.Archive.Objects;
        var s_ById = s_Objects.Where(p_O => p_O.Has("__guid")).ToDictionary(p_O => (Guid)p_O["__guid"]!);

        return new ImportedAnimationBank(s_Objects.Select(p_O => Object(p_O, s_ById)).ToList());
    }

    private static ImportedBankObject Object(Instance p_Source, Dictionary<Guid, Instance> p_ById) => p_Source.Layout.Name switch
    {
        "ClipControllerData" => new ClipController(Id(p_Source), Name(p_Source), (Guid)p_Source["Target"]!, (Guid)p_Source["Anim"]!,
            Convert.ToSingle(p_Source["NumTicks"]), Convert.ToSingle(p_Source["FPS"]), Convert.ToSingle(p_Source["FPSScale"]),
            Convert.ToByte(p_Source["Modes"]), Convert.ToSingle(p_Source["Distance"]), (float)p_Source["TickOffset"]!,
            (float)p_Source["TrimOffset"]!),
        "LoopingData" => Looping(p_Source, p_ById),
        "RootControllerUpdateAsset" => new ControllerUpdate(Id(p_Source), Name(p_Source)),
        "RootControllerFeatureAsset" => Feature(p_Source),
        _ => new SourceObject(p_Source),
    };

    private static Guid Id(Instance p_Source) => (Guid)p_Source["__guid"]!;

    private static string? Name(Instance p_Source) => (string?)p_Source["__name"];

    private static LoopingController Looping(Instance p_Source, Dictionary<Guid, Instance> p_ById)
    {
        var s_Subject = (Guid)p_Source["Subject"]!;
        if (!p_ById.TryGetValue(s_Subject, out var s_Clip) || s_Clip.Layout.Name != "ClipControllerData")
            throw new NotSupportedException($"{p_Source["__name"]} loops {s_Subject}, which is not a clip in the bank");

        return new LoopingController(Id(p_Source), Name(p_Source), s_Subject, Convert.ToSingle(s_Clip["NumTicks"]));
    }

    private static ControllerFeature Feature(Instance p_Source)
    {
        var s_Base = (Instance?)p_Source["__base"];
        var s_Root = (Guid)p_Source["RootControllerAsset"]!;

        var s_Name = Name(p_Source);
        if (s_Name != null && s_Name.StartsWith(c_RootPrefix, StringComparison.Ordinal))
            s_Name = s_Name[c_RootPrefix.Length..];

        var s_Controller = s_Root != Guid.Empty ? s_Root : (Guid?)s_Base?["ControllerAsset"] ?? Guid.Empty;
        return new ControllerFeature(Id(p_Source), s_Name, s_Controller, (Guid?)s_Base?["ControllerInitParams"] ?? Guid.Empty);
    }
}
