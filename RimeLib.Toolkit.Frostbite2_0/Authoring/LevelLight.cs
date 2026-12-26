using System.Numerics;
using fb;
using RimeLib.Content.Building;
using RimeLib.Frostbite.Core;
using RimeLib.Math;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>Another engine's light, sky and fog in a visual environment of Battlefield 3.</summary>
static class LevelLight
{
    const float c_Degrees = 180 / MathF.PI;

    /// <summary>The largest value in a sky texture, which leaves room for what its compression adds.</summary>
    const float c_Brightest = 0.95f;

    /// <summary>Metres the fog of the source is followed to. It hardly changes behind that.</summary>
    const int c_FogEnd = 4000;

    public static void Apply(ImportedEnvironment p_Source, DatabasePartitionBase p_Environment, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log)
    {
        T Component<T>() where T : ComponentData => p_Environment.Instances.OfType<T>().Single();

        var s_Light = Component<OutdoorLightComponentData>();
        s_Light.SunRotationX = (float)StableMath.Atan2(p_Source.ToSun.X, p_Source.ToSun.Z) * c_Degrees;
        if (s_Light.SunRotationX < 0)
            s_Light.SunRotationX += 360;
        s_Light.SunRotationY = (float)StableMath.Asin(p_Source.ToSun.Y) * c_Degrees;
        // The light comes from where the shadows show it to, so they are not made shorter once more.
        s_Light.SunShadowHeightScale = 1;
        s_Light.SunColor = Vector(p_Source.SunColor);
        s_Light.SkyColor = Vector(p_Source.SkyColor);
        s_Light.GroundColor = Vector(p_Source.GroundColor);

        // The level has no baked light that the engine could work out the shade from. It then takes the colours above.
        Component<EnlightenComponentData>().Enable = false;

        var s_Tonemap = Component<TonemapComponentData>();
        Expose(p_Source.Exposure, s_Tonemap);

        if (p_Source.ViewDistance is { } s_Distance)
            See(s_Distance, p_Environment);

        var s_Color = Component<ColorCorrectionComponentData>();
        s_Color.Brightness = Vector(p_Source.Brightness);
        s_Color.Contrast = Vector(p_Source.Contrast);
        s_Color.Saturation = Vector(p_Source.Saturation);
        s_Color.Hue = p_Source.Hue;
        s_Color.ColorGradingEnable = false;
        s_Color.ColorGradingTexture = new CtrRef<TextureAsset>();

        // The source has no dark corners. Off is not enough, as those of an environment below this one would then show.
        Component<VignetteComponentData>().Opacity = 0;

        // One picture has all of the sky from the zenith to the horizon. The other one, which goes on to the nadir, is the colour of the fog.
        var (s_Panorama, s_SkyMax) = Paint(2048, 512, 90, p_Source.Sky);
        var (s_Haze, s_HazeMax) = Paint(256, 128, 180, p_Source.Haze);
        var s_Brightness = System.Math.Max(s_SkyMax, s_HazeMax) / c_Brightest;
        var s_Sky = Component<SkyComponentData>();
        s_Sky.BrightnessScale = s_Brightness;
        s_Sky.PanoramicTexture = Texture(Image(s_Panorama, 2048, s_Brightness, true));
        s_Sky.PanoramicAlphaTexture = Texture(Image(Enumerable.Repeat(Vector3.One, 16).ToArray(), 4, 1, true));
        s_Sky.SkyGradientTexture = Texture(Image(s_Haze, 256, s_Brightness, false));
        s_Sky.PanoramicRotation = 0;
        s_Sky.PanoramicTileFactor = 1;
        (s_Sky.PanoramicUVMinX, s_Sky.PanoramicUVMaxX, s_Sky.PanoramicUVMinY, s_Sky.PanoramicUVMaxY) = (0, 1, 0, 1);
        s_Sky.SunSize = p_Source.SunDiscSize;
        s_Sky.SunScale = Luminance(p_Source.SunDiscColor) / Luminance(p_Source.SunColor);

        if (!p_Source.HasFlare)
            Component<SunFlareComponentData>().Enable = false;

        var s_Fog = Component<FogComponentData>();
        var (s_Curve, s_Error) = Cubic(p_Source.Fog);
        (s_Fog.Start, s_Fog.End, s_Fog.FogDistanceMultiplier) = (0, c_FogEnd, 1);
        s_Fog.Curve = new Vec4 { x = (float)s_Curve[3], y = (float)s_Curve[2], z = (float)s_Curve[1], w = (float)s_Curve[0] };
        s_Fog.FogGradientEnable = true;
        s_Fog.FogColorEnable = false;
        (s_Fog.TransparencyFadeStart, s_Fog.TransparencyFadeEnd, s_Fog.TransparencyFadeClamp) = (p_Source.TransparentFog.X, p_Source.TransparentFog.Y, p_Source.TransparentFog.Z);

        p_Log.WriteLine($"Sun {s_Light.SunRotationY:0.0} degrees high at {s_Light.SunRotationX:0.0}, light {p_Source.SunColor:0.00}, shade {p_Source.SkyColor:0.00} from above and {p_Source.GroundColor:0.00} from below, " +
                        $"sky up to {s_Brightness:0.00}, exposure {s_Tonemap.MinExposure:0.00} to {s_Tonemap.MaxExposure:0.00} for a middle grey of {s_Tonemap.MiddleGray:0.000}, fog at most {s_Error:0.000} off its curve.");

        CtrRef<TextureAsset> Texture(TextureImage p_Image)
        {
            var s_Texture = AssetPartitions.Texture(p_Folder.ToLowerInvariant(), p_Folder.ToLowerInvariant(), p_Image);
            p_Bundle.WithPartition(s_Texture.Partition).WithResource(s_Texture.Resource).WithChunk(s_Texture.Chunk);
            return new(s_Texture.Summary.Partition, s_Texture.Summary.Instance);
        }
    }

    /// <summary>Both engines work the exposure out in the same way, and the light is that of the source.</summary>
    internal static void Expose(ImportedExposure p_Source, TonemapComponentData p_Tonemap)
    {
        (p_Tonemap.MiddleGray, p_Tonemap.MinExposure, p_Tonemap.MaxExposure) = (p_Source.MiddleGray, p_Source.Min, p_Source.Max);
        p_Tonemap.ExposureAdjustTime = p_Source.AdjustTime;
        p_Tonemap.BloomScale = Vector(p_Source.Bloom);
    }

    /// <summary>Sets how far is seen. Without it the engine takes a distance of its own, which cuts the hills on the horizon.</summary>
    internal static void See(float p_Distance, DatabasePartitionBase p_Environment)
    {
        var s_Camera = p_Environment.Instances.OfType<CameraParamsComponentData>().SingleOrDefault();
        if (s_Camera == null)
        {
            var s_Entity = p_Environment.Instances.OfType<VisualEnvironmentEntityData>().Single();
            s_Camera = new CameraParamsComponentData
            {
                InstanceId = new DataContainerId.Guid(AssetIds.For(p_Environment.PartitionGuid.ToString(), "camera")),
                Transform = LevelComposer.Identity(),
                NearPlane = -1,
                SunShadowmapViewDistance = -1,
                IndexInBlueprint = (ushort)(s_Entity.Components.Count + 1),
                IsEventConnectionTarget = (sbyte)Realm.Realm_None,
                IsPropertyConnectionTarget = (sbyte)Realm.Realm_None,
            };
            p_Environment.AddInstance(s_Camera);
            s_Entity.Components.Add(new CtrRef<GameObjectData>(p_Environment.PartitionGuid, s_Camera.InstanceId));
            s_Entity.RuntimeComponentCount++;
        }

        s_Camera.ViewDistance = p_Distance;
    }

    static float Luminance(Vector3 p_Color) => Vector3.Dot(p_Color, new Vector3(0.2126f, 0.7152f, 0.0722f));

    static Vec3 Vector(Vector3 p_Vector) => new() { x = p_Vector.X, y = p_Vector.Y, z = p_Vector.Z };

    /// <summary>
    /// The colours by direction, a row for each step down from the zenith. The columns go around by the compass: the middle of the
    /// texture is at -z and a quarter is at -x, which is where the engine looks them up without a rotation.
    /// </summary>
    static (Vector3[] Texels, float Max) Paint(int p_Width, int p_Height, float p_Degrees, Func<Vector3, Vector3> p_Color)
    {
        var s_Texels = new Vector3[p_Width * p_Height];
        Parallel.For(0, p_Height, y =>
        {
            var (s_Sin, s_Cos) = ((float, float))StableMath.SinCos((y + 0.5f) / p_Height * p_Degrees / c_Degrees);
            for (var x = 0; x < p_Width; x++)
            {
                var (s_X, s_Z) = ((float, float))StableMath.SinCos((x + 0.5f) / p_Width * MathF.Tau);
                s_Texels[y * p_Width + x] = p_Color(new Vector3(-s_X * s_Sin, s_Cos, s_Z * s_Sin));
            }
        });

        return (s_Texels, s_Texels.Max(p_T => System.Math.Max(p_T.X, System.Math.Max(p_T.Y, p_T.Z))));
    }

    static TextureImage Image(Vector3[] p_Texels, int p_Width, float p_Scale, bool p_IsCompressed)
    {
        var s_Image = new TextureImage
        {
            Kind = TextureKind.Texture2D,
            Format = TexturePixelFormat.Argb8888,
            Options = TextureOptions.SrgbGamma | TextureOptions.NoSkipMip,
            Width = p_Width,
            Height = p_Texels.Length / p_Width,
            Data = p_Texels.SelectMany(p_T => new[] { ImageImport.Srgb(p_T.X / p_Scale), ImageImport.Srgb(p_T.Y / p_Scale), ImageImport.Srgb(p_T.Z / p_Scale), byte.MaxValue }).ToArray(),
        };
        if (p_IsCompressed)
        {
            ImageImport.GenerateMips(s_Image);
            ImageImport.Compress(s_Image);
        }

        return s_Image;
    }

    /// <summary>
    /// The cubic, from its constant on, that is nearest to the amount of fog, by the share of the way to the end of it. The constant
    /// is 0: the fog has the colour of the sky, so that even a little of it right in front of the camera makes rooms pale.
    /// </summary>
    internal static (double[] Terms, double Error) Cubic(Func<double, double> p_Fog)
    {
        const int c_Terms = 3, c_Samples = 400;
        // Near samples lie closer: most of what is seen is near.
        var s_Samples = Enumerable.Range(0, c_Samples + 1).Select(i => StableMath.Pow((double)i / c_Samples, 2)).Select(t => (T: t, Fog: p_Fog(t * c_FogEnd))).ToList();
        var s_Rows = new double[c_Terms, c_Terms + 1];
        foreach (var (t, s_Fog) in s_Samples)
        for (var i = 0; i < c_Terms; i++)
        {
            for (var j = 0; j < c_Terms; j++)
                s_Rows[i, j] += StableMath.Pow(t, i + j + 2);
            s_Rows[i, c_Terms] += s_Fog * StableMath.Pow(t, i + 1);
        }

        // Least squares by elimination. The matrix is positive definite, so no rows are swapped.
        for (var i = 0; i < c_Terms; i++)
        for (var k = 0; k < c_Terms; k++)
        {
            if (k == i)
                continue;

            var s_Factor = s_Rows[k, i] / s_Rows[i, i];
            for (var j = i; j <= c_Terms; j++)
                s_Rows[k, j] -= s_Factor * s_Rows[i, j];
        }

        double[] s_Terms = [0, .. Enumerable.Range(0, c_Terms).Select(i => s_Rows[i, c_Terms] / s_Rows[i, i])];
        double At(double t) => System.Math.Clamp(s_Terms[0] + t * (s_Terms[1] + t * (s_Terms[2] + t * s_Terms[3])), 0, 1);
        return (s_Terms, s_Samples.Max(p_S => System.Math.Abs(At(p_S.T) - p_S.Fog)));
    }
}
