using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.IO;

namespace RimeLib.Havok.Frostbite2_0.Converters;

/// <summary>
/// Reads HavokPhysicsData resources: the Frostbite header and both Havok packfiles. A later engine
/// whose Havok lays shapes out differently derives from this and brings its own shape reader.
/// </summary>
public class HavokConverter : IHavokConverter, IHavokMaterials
{
    public virtual EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2_0 };

    /// <summary>How this engine's Havok lays its shapes out.</summary>
    protected virtual ShapeReader CreateShapeReader() => new();

    /// <summary>The resource read from a copy in memory, which its packfiles' readers go on reading after this returns.</summary>
    private HavokPhysicsData Read(IResourceObject p_Resource)
    {
        byte[] s_Data;
        s_Data = p_Resource.ReadAll();
        return Read(s_Data);
    }

    private static HavokPhysicsData Read(byte[] p_Resource) => new(new RimeReader(new MemoryStream(p_Resource)));

    public IEnumerable<hkpTransform> GetTransforms(IResourceObject p_Resource, IEngineMounter p_Mounter) => Read(p_Resource).GetTransforms();

    public HavokCollision ReadCollision(byte[] p_Resource)
    {
        var s_PhysicsData = Read(p_Resource);

        var s_Wrapper = new hkpPhysicsWrapper
        {
            PartCount = s_PhysicsData.PartCount,
            Scale = s_PhysicsData.Scale,
            MaterialCountUsed = s_PhysicsData.MaterialCountUsed,
            HighestMaterialIndex = s_PhysicsData.HighestMaterialIndex,
            PartTranslations = s_PhysicsData.PartTranslations.Select(p_T => new Vector3(p_T.X, p_T.Y, p_T.Z)).ToList(),
            LocalAabbs = s_PhysicsData.LocalAabbs.Select(p_A => new[] { p_A.Min.X, p_A.Min.Y, p_A.Min.Z, p_A.Max.X, p_A.Max.Y, p_A.Max.Z }).ToList(),
            MaterialIndices = s_PhysicsData.MaterialIndices.ToList(),
            MaterialFlagsAndIndices = s_PhysicsData.MaterialFlagsAndIndices.ToList(),
        };

        return new HavokCollision(s_PhysicsData.GetShapes(CreateShapeReader()), s_Wrapper);
    }

    public IReadOnlyList<uint> GetMaterialFlagsAndIndices(IResourceObject p_Resource) => Read(p_Resource).MaterialFlagsAndIndices;

    public byte[] WithMaterialFlagsAndIndices(byte[] p_Resource, Func<uint, uint> p_Map)
    {
        var s_Physics = Read(p_Resource);
        s_Physics.MaterialFlagsAndIndices = s_Physics.MaterialFlagsAndIndices.Select(p_Map).ToList();
        if (!s_Physics.Serialize(out var s_Data))
            throw new InvalidDataException("The physics resource could not be written.");
        return s_Data;
    }
}
