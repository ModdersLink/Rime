using System.Numerics;
using RimeLib.Math;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>Reads the light, the sky and the fog that a level starts with.</summary>
public static class WeatherReader
{
    private const string c_MultiplyAddAlpha = "PcbmMultiplyAddAlpha";
    private const float c_Radians = MathF.PI / 180;

    /// <summary>The camera's nearest distance, which the distance of the fog is worked out with.</summary>
    private const double c_Near = 0.1;

    /// <returns>None for a level without weather.</returns>
    public static ImportedEnvironment? Read(GameContent p_Content, DbxInstance p_Level, Func<string, TextureImage?> p_Texture)
    {
        var s_System = FindSystem(p_Content, p_Level);
        var s_Weather = p_Content.Follow(s_System, "WeatherSystem");
        if (s_System == null || s_Weather == null)
            return null;

        var s_State = p_Content.Follow(s_Weather.Partition, s_Weather.References("States").ElementAtOrDefault(StartState(p_Level.Partition, p_Content.Follow(s_System, "Settings")))) ??
                      throw new InvalidDataException($"The weather {s_Weather.Partition.Name} does not have the state that the level starts with.");
        DbxInstance Part(string p_Name) => p_Content.Follow(s_State, p_Name) ?? throw new InvalidDataException($"The weather {s_State.Partition.Name} has no {p_Name}.");
        var (s_Sun, s_Light, s_Post) = (Part("Sun"), Part("OutdoorLight"), Part("PostProcess"));

        var (t, p) = (s_Sun.Float("Theta") * c_Radians, s_Sun.Float("Phi") * c_Radians);
        var s_ToSun = -new Vector3((float)StableMath.Sin(p) * (float)StableMath.Cos(t), (float)StableMath.Cos(p), (float)StableMath.Sin(p) * (float)StableMath.Sin(t));
        // The light can come from higher than the sun is seen, for shorter shadows.
        var s_ToLight = Vector3.Normalize(s_ToSun with { Y = s_ToSun.Y / s_Light.Float("ShadowScale", 1) });
        var s_Sky = Sky(Part("Sky"), s_ToSun);
        var s_Clouds = Clouds(p_Content, s_System, s_Weather, Part("Clouds"), p_Texture);

        // The sky that indirect light comes from lights the shade too.
        var s_Top = Color(s_Light, "TopColor") * s_Light.Float("TopColorIntensity");
        var s_Shade = s_Top + Color(s_Light, "EnlightenSkyColor") * s_Light.Float("EnlightenSkyColorIntensity");

        return new ImportedEnvironment
        {
            IsShared = !Folder(s_State).StartsWith(Folder(s_Weather), StringComparison.OrdinalIgnoreCase),
            ToSun = s_ToLight,
            SunColor = Color(s_Light, "KeyColor") * s_Light.Float("KeyColorIntensity"),
            SkyColor = s_Shade,
            // The ground throws back as much of the added light as of the rest, or ceilings and undersides stay dark.
            GroundColor = Color(s_Light, "BottomColor") * s_Light.Float("BottomColorIntensity") * (s_Top.Length() > 0 ? s_Shade.Length() / s_Top.Length() : 1),
            HasFlare = p_Content.Follow(s_State, "LensFlare") != null,
            SunDiscSize = s_Sun.Float("Size"),
            SunDiscColor = Color(s_Sun, "Color") * s_Sun.Float("Gain") * s_Sun.Float("Gain"),
            Haze = s_Sky,
            Sky = p_Direction => s_Clouds(p_Direction, s_Sky(p_Direction)),
            Fog = Fog(s_State, Part("Fog")),
            TransparentFog = new Vector3(s_State.Float("FadeTransparentStart"), s_State.Float("FadeTransparentEnd"), s_State.Float("FadeTransparentClamp")),
            ViewDistance = s_State.Float("WorldViewDistance") is > 0 and var s_Distance ? s_Distance : null,
            Exposure = Exposure(s_Post),
            Brightness = Color(s_Post, "Brightness"),
            Contrast = Color(s_Post, "Contrast"),
            Saturation = Color(s_Post, "Saturation"),
            Hue = s_Post.Float("Hue"),
        };
    }

    private static string Folder(DbxInstance p_Instance) => p_Instance.Partition.Name[..(p_Instance.Partition.Name.LastIndexOf('/') + 1)];

    internal static ImportedExposure Exposure(DbxInstance p_Post)
    {
        var s_Exposure = new ImportedExposure(p_Post.Float("MiddleGray"), p_Post.Float("MinExposure"), p_Post.Float("MaxExposure"), p_Post.Float("TonemapAdjustTime"), Color(p_Post, "BloomScale"));
        return s_Exposure is { MiddleGray: > 0, Max: > 0 } && s_Exposure.Min <= s_Exposure.Max ? s_Exposure
            : throw new InvalidDataException($"{p_Post.Partition.Name} has the middle grey {s_Exposure.MiddleGray} and an exposure from {s_Exposure.Min} to {s_Exposure.Max}.");
    }

    /// <summary>The weather is one of the level's objects, or in a prefab that the level has.</summary>
    internal static DbxInstance? FindSystem(GameContent p_Content, DbxInstance p_Level) => p_Content.FollowAll(p_Level, "Objects")
        .Select(p_O => p_O.Type == "ReferenceObjectData" ? p_Content.Follow(p_Content.Follow(p_O, "ReferencedObject"), "Object") : p_O)
        .FirstOrDefault(p_O => p_O?.Type == "WeatherSystemEntityData");

    /// <summary>The state the level's own objects set when it starts, or that of the settings when none does.</summary>
    internal static int StartState(DbxPartition p_Level, DbxInstance? p_Settings)
    {
        var s_Setters = p_Level.Instances.Where(p_I => p_I.Type == "WeatherStateEntityData").ToList();
        return s_Setters.Where(p_I => p_I.Bool("StartTransitionOnSpawn")).Select(p_I => p_I.Integer("State"))
            .Concat(s_Setters.Select(p_I => p_I.Integer("DefaultState"))).Append(p_Settings?.Integer("ActiveState") ?? 0).First();
    }

    private static Vector3 Color(DbxInstance p_Instance, string p_Field) =>
        p_Instance.Field(p_Field)?.Floats() is [var r, var g, var b, ..] ? new Vector3(r, g, b) : throw new InvalidDataException($"{p_Instance.Partition.Name} has no {p_Field}.");

    private static Vector2 Pair(DbxInstance p_Instance, string p_Field) =>
        p_Instance.Field(p_Field)?.Floats() is [var x, var y, ..] ? new Vector2(x, y) : throw new InvalidDataException($"{p_Instance.Partition.Name} has no {p_Field}.");

    private static float Smooth(float p_Value)
    {
        var t = System.Math.Clamp(p_Value, 0, 1);
        return t * t * (3 - 2 * t);
    }

    /// <summary>
    /// The colour of the clear sky in a direction, which is also that of the fog: one that depends on the height, haze near
    /// the horizon and a wide glow around the sun.
    /// </summary>
    private static Func<Vector3, Vector3> Sky(DbxInstance p_Sky, Vector3 p_ToSun)
    {
        Vector4 Curve(string p_Channel) => p_Sky.Field("HorizontalCoefficients" + p_Channel)?.Floats() is [var a, var b, var c, var d, ..] ? new Vector4(a, b, c, d) : default;
        var (s_Red, s_Green, s_Blue) = (Curve("R"), Curve("G"), Curve("B"));
        var s_Gain = p_Sky.Float("HorizontalGain");
        var s_Haze = Color(p_Sky, "HazeColor");
        var (s_HazeMin, s_HazeMax) = (p_Sky.Float("HazeFadeMin"), p_Sky.Float("HazeFadeMax"));
        var s_Glow = Color(p_Sky, "HaloColor") * p_Sky.Float("HaloGain");
        var (s_Middle, s_Width) = (Pair(p_Sky, "Mu"), Vector2.Max(Pair(p_Sky, "Sigma"), new Vector2(1e-3f)));
        var (s_Power, s_AlphaGain) = (p_Sky.Float("HaloAlphaPower", 1), p_Sky.Float("HaloAlphaGain", 1));
        var (s_BleedGain, s_BleedPower) = (p_Sky.Float("HaloBleedGain"), p_Sky.Float("HaloBleedPower"));
        var s_Behind = p_Sky.Float("HaloBackReflectionGain");

        // The glow is a bell curve over the plane that faces the sun.
        var s_Across = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, p_ToSun));
        var s_Along = Vector3.Cross(p_ToSun, s_Across);

        return p_Direction =>
        {
            var s_At = (new Vector2(Vector3.Dot(p_Direction, s_Across), Vector3.Dot(p_Direction, s_Along)) - s_Middle) / s_Width;
            var s_Amount = (float)StableMath.Exp(-s_At.LengthSquared() / 2) / (MathF.Tau * s_Width.X * s_Width.Y);
            s_Amount = (float)StableMath.Pow(s_Amount, s_Power) * StableMath.Lerp(s_Behind, 1, Smooth((Vector3.Dot(p_Direction, p_ToSun) + 1) / 2));
            var s_Bleed = s_BleedGain > 0 ? (float)StableMath.Pow(s_Amount * s_BleedGain, s_BleedPower) : 0;

            var h = System.Math.Clamp(p_Direction.Y, 0, 1);
            var s_Terms = new Vector4(h * h * h, h * h, h, 1);
            var s_Clear = Vector3.Clamp(new Vector3(Vector4.Dot(s_Terms, s_Red), Vector4.Dot(s_Terms, s_Green), Vector4.Dot(s_Terms, s_Blue)), Vector3.Zero, Vector3.One) * s_Gain;
            var s_Hazy = System.Math.Max(1 - Smooth((p_Direction.Y - s_HazeMin) / (s_HazeMax - s_HazeMin)) - s_Bleed, 0);
            return StableMath.Lerp(StableMath.Lerp(s_Clear, s_Glow, s_Amount * s_AlphaGain), s_Haze, s_Hazy);
        };
    }

    /// <summary>Puts the picture of the clouds before the clear sky.</summary>
    private static Func<Vector3, Vector3, Vector3> Clouds(GameContent p_Content, DbxInstance p_System, DbxInstance p_Weather, DbxInstance p_Clouds, Func<string, TextureImage?> p_Texture)
    {
        const string c_Panorama = "PanoramicCloudLayer";
        Dictionary<string, DbxNode> Layer(DbxInstance? p_Instance) => p_Instance?.Field(c_Panorama) is { } s_Node ? DbxInstance.Named(s_Node) : [];
        var s_Pictures = Layer(p_Content.Follow(p_Content.Follow(p_Weather, "Setup"), "Clouds"));
        TextureSampler? Picture(string p_Field) =>
            s_Pictures.GetValueOrDefault(p_Field)?.Reference is { } s_Name && DbxPartition.Split(s_Name).Partition is { } s_Texture && p_Texture(s_Texture) is { } s_Image ? new TextureSampler(s_Image) : null;
        if (Picture("PanoramicTexture") is not { } s_Panorama)
            return (_, p_Sky) => p_Sky;

        var s_Layer = Layer(p_Clouds);
        float Value(string p_Field) => s_Layer.GetValueOrDefault(p_Field)?.Floats() is [var s_Number, ..] ? s_Number : throw new InvalidDataException($"The clouds {p_Clouds.Partition.Name} have no {p_Field}.");
        var s_IsMultiplied = p_Content.Follow(p_System, "Settings")?.Text("PanoramicCloudBlendMode") == c_MultiplyAddAlpha;
        var s_Alpha = s_IsMultiplied ? Picture("PanoramicAlphaTexture") : null;
        var s_Turn = Value("Rotation") * c_Radians;
        var s_End = Value("PanoramicUVMaxY") * MathF.Tau;
        var s_Threshold = new Vector3(Value("AdditiveThreshhold"));
        var s_Amount = Value("Trancparency") * 0.98f;

        return (p_Direction, p_Sky) =>
        {
            var u = ((float)StableMath.Atan2(p_Direction.Z, p_Direction.X) + s_Turn) / MathF.Tau + 0.5f;
            var v = (float)StableMath.Acos(System.Math.Clamp(p_Direction.Y, -1, 1)) / s_End;
            if (v > 1)
                return p_Sky;

            // The picture ends at the zenith and does not go on with its other side.
            v = System.Math.Clamp(v, 0.5f / s_Panorama.Height, 1 - 0.5f / s_Panorama.Height);
            var s_Texel = s_Panorama.Linear(u, v);
            var s_Color = new Vector3(s_Texel.X, s_Texel.Y, s_Texel.Z) - s_Threshold;
            return s_IsMultiplied
                ? StableMath.Lerp(p_Sky, Vector3.Max(s_Color, Vector3.Zero) * (Vector3.One + p_Sky), (s_Alpha?.Raw(u, v).X ?? s_Texel.W) * s_Amount)
                : Vector3.Max(p_Sky + s_Color * s_Amount, Vector3.Zero);
        };
    }

    /// <summary>
    /// How much of what is seen at a distance is fog. The engine works the distance out from the depth with a nearer end of the
    /// view than it was drawn with, and looks the amount up on a line of four pieces.
    /// </summary>
    private static Func<double, double> Fog(DbxInstance p_State, DbxInstance p_Fog)
    {
        double s_Far = p_State.Float("WorldViewDistance"), s_Range = System.Math.Min(p_State.Float("ViewDistance"), s_Far);
        double s_Min = p_State.Float("Zmin"), s_Max = p_State.Float("Zmax");
        Vector2[] s_Line = [Vector2.Zero, Pair(p_Fog, "LinearPoint1"), Pair(p_Fog, "LinearPoint2"), Pair(p_Fog, "LinearPoint3"), Vector2.One];

        return p_Distance =>
        {
            if (p_Distance <= c_Near)
                return 0;

            var (a, b) = (s_Far / (s_Far - c_Near), s_Range / (s_Range - c_Near));
            var s_Distance = c_Near * b / (b - a + c_Near * a / p_Distance);
            var x = Smooth((float)((s_Distance / (s_Range + c_Near) - s_Min) / (s_Max - s_Min)));
            var i = 1;
            while (i < s_Line.Length - 1 && x > s_Line[i].X)
                i++;
            var (s_From, s_To) = (s_Line[i - 1], s_Line[i]);
            return System.Math.Clamp(s_From.Y + (s_To.Y - s_From.Y) * (x - s_From.X) / (s_To.X - s_From.X), 0, 1);
        };
    }
}
