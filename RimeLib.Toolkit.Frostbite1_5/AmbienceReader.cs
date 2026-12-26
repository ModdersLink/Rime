using System.Numerics;
using RimeLib.Math;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>
/// The effects that always play and the sound of each area. Their own definitions have no counterpart in other engines, so only
/// their kind is read, which the game has in their names alone.
/// </summary>
public static class AmbienceReader
{
    /// <summary>The effects that play without an event are in this folder, as are those of battles far away.</summary>
    private const string c_Ambient = "/ambient/";

    /// <summary>The first word that is in the name counts.</summary>
    private static readonly (string Word, EffectKind Kind)[] s_Effects =
    [
        ("smokepillar", EffectKind.SmokeColumn), ("sandmist", EffectKind.Dust), ("dust", EffectKind.Dust), ("ember", EffectKind.Embers), ("debris", EffectKind.Litter), ("debirs", EffectKind.Litter), ("burningash", EffectKind.Embers), ("snowstorm", EffectKind.Snow), ("frosty", EffectKind.Snow),
        ("paper", EffectKind.Litter), ("trash", EffectKind.Litter), ("pieces_all", EffectKind.Litter), ("bags_all", EffectKind.Litter), ("leaves", EffectKind.Leaves), ("leaf", EffectKind.Leaves), ("smokedrift", EffectKind.Smoke), ("fire", EffectKind.Fire),
        ("groundsmoke", EffectKind.GroundSmoke), ("smoke", EffectKind.Smoke), ("sand", EffectKind.Dust), ("mist", EffectKind.Mist), ("fog", EffectKind.Mist),
    ];

    private static readonly (string Word, SoundscapeKind Kind)[] s_Sounds =
    [
        ("beach", SoundscapeKind.Shore), ("shore", SoundscapeKind.Shore), ("coast", SoundscapeKind.Shore), ("ocean", SoundscapeKind.Shore), ("dock", SoundscapeKind.Harbour),
        ("harbour", SoundscapeKind.Harbour), ("harbor", SoundscapeKind.Harbour), ("port", SoundscapeKind.Harbour), ("industry", SoundscapeKind.Industry), ("industrial", SoundscapeKind.Industry),
        ("factory", SoundscapeKind.Industry), ("area_base", SoundscapeKind.Industry), ("village", SoundscapeKind.Town), ("town", SoundscapeKind.Town), ("city", SoundscapeKind.Town), ("urban", SoundscapeKind.Town),
        ("river", SoundscapeKind.River), ("water", SoundscapeKind.Shore), ("jungle", SoundscapeKind.Forest), ("forest", SoundscapeKind.Forest), ("woods", SoundscapeKind.Forest), ("mountain", SoundscapeKind.Mountain),
        ("snow", SoundscapeKind.Mountain), ("arctic", SoundscapeKind.Mountain), ("field", SoundscapeKind.Field), ("desert", SoundscapeKind.Field),
    ];

    private static readonly string[] s_Sizes = ["s", "m", "l", "xl", "xxl"];

    public static ImportedAmbience Read(GameContent p_Content, DbxInstance p_Level)
    {
        var s_Objects = p_Level.Partition.Instances;
        // A sequence plays the parts of an event one after another, and starts gusts of wind now and then.
        var s_Played = s_Objects.Where(p_O => p_O.Type == "SequenceData").SelectMany(p_O => p_O.References("Targets")).Select(p_R => DbxPartition.Split(p_R).Id).ToHashSet();
        var s_Emitters = new Dictionary<string, List<DbxPartition>>();
        List<DbxPartition> EmittersOf(string p_Name) => s_Emitters.TryGetValue(p_Name, out var s_Of) ? s_Of : s_Emitters[p_Name] = Emitters(p_Content, p_Level.Partition.Name, p_Name);

        var s_Effects =
            from s_Object in s_Objects
            let s_Reference = s_Object.Type switch
            {
                "GameEffectEntityData" when s_Object.Bool("Enabled") => s_Object.Reference("Effect"),
                "ReferenceObjectData" => s_Object.Reference("ReferencedObject"),
                _ => null,
            }
            where s_Reference != null
            let s_Name = DbxPartition.Split(s_Reference).Partition?.ToLowerInvariant()
            where s_Name?.StartsWith("fx/", StringComparison.Ordinal) == true && s_Name.Contains(c_Ambient)
            let s_Effect = Effect(s_Object.Id, s_Name[(s_Name.LastIndexOf('/') + 1)..], s_Object.Transform())
            where !s_Played.Contains(s_Object.Id) || !IsOfBlast(s_Effect.Kind)
            select Measured(s_Effect, EmittersOf(s_Name));

        var s_Sounds =
            from s_Area in s_Objects
            where s_Area.Type == "SoundAreaEntityData" && s_Area.Bool("Enabled")
            let s_Sound = s_Area.Reference("Sound") is { } s_Reference ? DbxPartition.Split(s_Reference).Partition : null
            let s_First = p_Content.FollowAll(s_Area, "Geometry").FirstOrDefault()
            where s_Sound != null && s_First != null
            select Soundscape(s_Area, s_Sound[(s_Sound.LastIndexOf('/') + 1)..].ToLowerInvariant(), s_First, Ring(p_Content, s_First).ToList());

        return new ImportedAmbience(s_Effects.ToList(), s_Sounds.Where(p_S => p_S.Corners.Count >= 3).ToList());
    }

    public static ImportedEffect Effect(string p_Id, string p_Name, Matrix4x4 p_Transform)
    {
        var s_Size = p_Name.Split('_').Select(p_Part => Array.IndexOf(s_Sizes, p_Part)).Where(p_S => p_S >= 0).DefaultIfEmpty(1).Last();
        return new ImportedEffect(p_Id, p_Name, Kind(s_Effects, p_Name), s_Size, p_Transform.Translation, (float)StableMath.Atan2(p_Transform.M31, p_Transform.M33));
    }

    /// <summary>An effect with the reach of the emitter that reaches farthest. The size in its name says little: the same one is used for puffs of 7 and of 45 m.</summary>
    public static ImportedEffect Measured(ImportedEffect p_Effect, IReadOnlyList<DbxPartition> p_Emitters)
    {
        var s_Flames = p_Effect.Kind == EffectKind.Fire && p_Emitters.Count > 0 && !p_Emitters.Any(p_E => p_E.Name.Contains("smoke", StringComparison.OrdinalIgnoreCase));
        return p_Effect with
        {
            Kind = s_Flames ? EffectKind.Flames : p_Effect.Kind,
            Reach = p_Emitters.Select(p_E => s_Flames ? Size(p_E) : Reach(p_E)).DefaultIfEmpty().Max() is > 0 and var s_Farthest ? s_Farthest : null,
        };
    }

    private static List<DbxPartition> Emitters(GameContent p_Content, string p_Level, string p_Effect)
    {
        var s_Emitters =
            from s_Entity in p_Content.Partition(p_Effect)?.Instances ?? []
            where s_Entity.Type == "EmitterEntityData" && s_Entity.Reference("Emitter") != null
            // The emitters are in the game once for each level.
            let s_Name = DbxPartition.Split(s_Entity.Reference("Emitter")!).Partition ?? p_Effect
            let s_Emitter = p_Content.Partition($"{p_Level}/{s_Name}") ?? p_Content.Partition(s_Name)
            where s_Emitter != null
            select s_Emitter;
        return s_Emitters.ToList();
    }

    /// <summary>The largest size of a puff of an emitter times its seconds.</summary>
    private static float Reach(DbxPartition p_Emitter) => Size(p_Emitter) * (Processor(p_Emitter, "UpdateAgeData")?.Float("Lifetime") ?? 0);

    private static float Size(DbxPartition p_Emitter)
    {
        var s_Growth = Processor(p_Emitter, "UpdateSizeData")?.Reference("Pre") is { } s_Reference ? p_Emitter.Find(DbxPartition.Split(s_Reference).Id) : null;
        return (Processor(p_Emitter, "SpawnSizeData")?.Float("Size") ?? 0) * Peak(s_Growth);
    }

    private static DbxInstance? Processor(DbxPartition p_Emitter, string p_Type) => p_Emitter.Instances.FirstOrDefault(p_I => p_I.Type == p_Type);

    /// <summary>The highest value of a curve over the life of a puff, one without a curve.</summary>
    private static float Peak(DbxInstance? p_Curve)
    {
        if (p_Curve?.Type != "PolynomialData" || p_Curve.Field("Coefficients")?.Floats() is not { Length: >= 4 } c)
            return 1;

        var s_Peak = Enumerable.Range(0, 21).Select(p_I => p_I / 20f).Max(t => ((c[0] * t + c[1]) * t + c[2]) * t + c[3]) * p_Curve.Float("ScaleValue", 1);
        return System.Math.Clamp(s_Peak, p_Curve.Float("MinClamp"), System.Math.Max(p_Curve.Float("MinClamp"), p_Curve.Float("MaxClamp", float.MaxValue)));
    }

    /// <summary>Whether an effect that a sequence starts is what a blast leaves for a moment, and must not play all the time.</summary>
    public static bool IsOfBlast(EffectKind? p_Kind) => p_Kind is EffectKind.Smoke or EffectKind.GroundSmoke;

    public static SoundscapeKind? Sound(string p_Name) => Kind(s_Sounds, p_Name);

    /// <summary>The corners of an area: a ring of objects of which each names the next.</summary>
    public static IEnumerable<Vector3> Ring(GameContent p_Content, DbxInstance? p_First)
    {
        var s_Seen = new HashSet<string>();
        for (var s_Corner = p_First; s_Corner != null && s_Seen.Add(s_Corner.Id); s_Corner = p_Content.Follow(s_Corner, "Next"))
        {
            // The entity of the area itself can be in the ring, and has a place of its own.
            if (s_Corner.Type == "AreaGeometryEntityData")
                yield return s_Corner.Transform().Translation;
        }
    }

    private static ImportedSoundscape Soundscape(DbxInstance p_Area, string p_Name, DbxInstance p_First, IReadOnlyList<Vector3> p_Corners)
    {
        var s_Low = p_Area.Float("MinY");
        return new ImportedSoundscape(p_Area.Id, p_Name, Sound(p_Name), p_Corners.Select(p_C => p_C with { Y = s_Low }).ToList(), p_First.Float("Height"), p_Area.Float("FadeWidth"));
    }

    private static T? Kind<T>((string Word, T Kind)[] p_Words, string p_Name) where T : struct =>
        p_Words.Where(p_W => p_Name.Contains(p_W.Word, StringComparison.OrdinalIgnoreCase)).Select(p_W => (T?)p_W.Kind).FirstOrDefault();
}
