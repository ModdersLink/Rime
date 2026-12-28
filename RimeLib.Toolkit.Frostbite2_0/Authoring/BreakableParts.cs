using System.Numerics;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// Gives a static model a component for each part that breaks, with the states of its health. A state shows one part of the
/// composite mesh and has the shapes with the same number, and its objects appear when the part comes into it. So the game's own
/// lamp posts and fences are made.
/// </summary>
public static class BreakableParts
{
    /// <summary>How far, in metres, a window can be from the wall that it is in.</summary>
    const float c_Near = 0.25f;

    /// <param name="p_Bounds">The box around each piece.</param>
    /// <param name="p_Effect">Finds the blueprint of an effect.</param>
    public static void Apply(DatabasePartition p_Partition, AssetDocument p_Asset, ImportedModel p_Model, IReadOnlyList<(Vector3 Min, Vector3 Max)> p_Bounds,
        Func<string, (GUID Partition, GUID Instance)> p_Effect)
    {
        CtrRef<T> Add<T>(string p_Key, DataContainer p_Instance) where T : DataContainer
        {
            var s_Id = (GUID)AssetIds.For(p_Asset.Id, p_Key);
            p_Partition.InstanceMap[s_Id] = p_Instance;
            return new CtrRef<T>(p_Partition.PartitionGuid, s_Id);
        }

        var s_Static = p_Partition.InstanceMap.Values.OfType<StaticModelEntityData>().Single();
        foreach (var s_Id in p_Partition.InstanceMap.Where(p_I => p_I.Value is PartComponentData or HealthStateData).Select(p_I => p_I.Key).ToList())
            p_Partition.InstanceMap.Remove(s_Id);
        s_Static.Components.Clear();
        s_Static.PhysicsPartInfos.Clear();
        s_Static.NetworkInfo.PartNetworkIdRanges.Clear();

        var (s_Parts, s_Links) = Support(p_Model, p_Bounds);
        if (s_Parts.Count > sbyte.MaxValue)
            throw new BuildException(BuildError.Unsupported, $"The model {p_Model.Name} has {s_Parts.Count} parts, more than a model can.");

        var s_Infos = Enumerable.Range(0, p_Model.Pieces.Count).Select(_ => new PhysicsPartInfo()).ToList();
        var s_LinkData = s_Links.Select((p_L, i) => Add<PartLinkData>($"link/{i}", new PartLinkData { PartComponentIndex1 = (uint)p_L.First, PartComponentIndex2 = (uint)p_L.Second })).ToList();
        var s_NetworkId = 0u;
        for (var i = 0; i < s_Parts.Count; i++)
        {
            var s_Part = s_Parts[i];
            var s_Component = new PartComponentData
            {
                Transform = Transform(Vector3.Zero), IndexInBlueprint = (ushort)(i + 1), IsEventConnectionTarget = 3, IsPropertyConnectionTarget = 3,
                IsNetworkable = true, IsSupported = s_Part.IsSupported, IsFragile = s_Part.IsFragile, IsWindow = SurfaceOf(p_Model, s_Part) == SurfaceKind.Glass,
            };
            foreach (var (s_Index, s_Link) in s_Links.Index().Where(p_L => p_L.Item.First == i || p_L.Item.Second == i))
                s_Component.PartLinks.Add(s_LinkData[s_Index]);

            for (var s = 0; s < s_Part.States.Count; s++)
            {
                var s_State = s_Part.States[s];
                var s_IsGone = s > 0 && s == s_Part.States.Count - 1;
                var s_Data = new HealthStateData
                {
                    Health = s_State.Health, PartIndex = s_State.Piece is { } s_Piece ? (uint)s_Piece : uint.MaxValue, PhysicsEnabled = true, CopyDamageToBanger = true,
                    CanSupportOtherParts = !s_IsGone,
                };
                if (s_State.Piece is { } s_Shown)
                    (s_Infos[s_Shown].PartComponentIndex, s_Infos[s_Shown].HealthStateIndex) = ((uint)i, (uint)s);
                if (s > 0 && s_Part.States[0].Piece is { } s_Whole)
                {
                    var (s_Min, s_Max) = p_Bounds[s_Whole];
                    var s_Size = s_Max - s_Min;
                    foreach (var s_Name in s_State.Debris.Select(p_D => Surfaces.Debris(p_D, System.Math.Max(s_Size.X, System.Math.Max(s_Size.Y, s_Size.Z)))).Distinct())
                        s_Data.Objects.Add(Add<GameObjectData>($"part/{i}/{s}/{s_Name}", Reference(p_Effect(s_Name), (s_Min + s_Max) / 2)));
                }

                s_Component.HealthStates.Add(Add<HealthStateData>($"part/{i}/{s}", s_Data));
            }

            s_Static.Components.Add(Add<GameObjectData>($"part/{i}", s_Component));

            // The server tells the clients by these numbers which states are over. The last one never is.
            var s_Ids = (uint)s_Part.States.Count - 1;
            s_Static.NetworkInfo.PartNetworkIdRanges.Add(s_Ids == 0 ? new IndexRange { First = uint.MaxValue, Last = uint.MaxValue } : new IndexRange { First = s_NetworkId, Last = s_NetworkId + s_Ids - 1 });
            s_NetworkId += s_Ids;
        }

        s_Static.RuntimeComponentCount = (sbyte)s_Parts.Count;
        s_Static.NetworkInfo.NetworkIdCount = s_NetworkId;
        s_Static.PartLinks.AddRange(s_LinkData);
        s_Static.PhysicsPartInfos.AddRange(s_Infos);
    }

    /// <summary>
    /// The parts and links with the engine's rule in mind: when a model has links, all that no link leads to from a supported
    /// part falls with the first damage. So a window hangs in its wall, and what else the source holds up by itself is supported.
    /// </summary>
    public static (IReadOnlyList<ImportedPart> Parts, IReadOnlyList<(int First, int Second)> Links) Support(ImportedModel p_Model, IReadOnlyList<(Vector3 Min, Vector3 Max)> p_Bounds)
    {
        var s_Parts = p_Model.Destruction!.Parts.ToList();
        var s_Links = p_Model.Destruction.Links.ToList();
        for (var i = 0; i < s_Parts.Count; i++)
        {
            if (SurfaceOf(p_Model, s_Parts[i]) != SurfaceKind.Glass || s_Parts[i].IsSupported || s_Links.Any(p_L => p_L.First == i || p_L.Second == i) || Wall(i) is not { } s_Wall)
                continue;
            s_Links.Add((s_Wall, i));
            s_Parts[i] = s_Parts[i] with { IsFragile = true };
        }

        if (s_Links.Count == 0)
            return (s_Parts, s_Links);

        var s_Held = new HashSet<int>();
        void Hold(int p_Part)
        {
            if (!s_Held.Add(p_Part))
                return;
            foreach (var (s_First, s_Second) in s_Links)
            {
                if (s_First == p_Part)
                    Hold(s_Second);
                else if (s_Second == p_Part)
                    Hold(s_First);
            }
        }

        foreach (var (i, _) in s_Parts.Index().Where(p_P => p_P.Item.IsSupported))
            Hold(i);
        foreach (var i in Enumerable.Range(0, s_Parts.Count).OrderBy(p_I => s_Parts[p_I].IsFragile))
        {
            if (s_Held.Contains(i))
                continue;
            s_Parts[i] = s_Parts[i] with { IsSupported = true };
            Hold(i);
        }

        return (s_Parts, s_Links);

        int? Wall(int p_Window)
        {
            if (s_Parts[p_Window].States[0].Piece is not { } s_Pane)
                return null;
            var s_Middle = (p_Bounds[s_Pane].Min + p_Bounds[s_Pane].Max) / 2;
            float Distance((Vector3 Min, Vector3 Max) p_Box) => Vector3.Distance(s_Middle, Vector3.Clamp(s_Middle, p_Box.Min, p_Box.Max));
            float Volume((Vector3 Min, Vector3 Max) p_Box) => (p_Box.Max.X - p_Box.Min.X) * (p_Box.Max.Y - p_Box.Min.Y) * (p_Box.Max.Z - p_Box.Min.Z);
            return s_Parts.Index().Where(p_P => p_P.Item.States is [{ Piece: { } s_Piece }, _, ..] && SurfaceOf(p_Model, p_P.Item) != SurfaceKind.Glass && Distance(p_Bounds[s_Piece]) < c_Near)
                .OrderBy(p_P => Volume(p_Bounds[p_P.Item.States[0].Piece!.Value])).Select(p_P => (int?)p_P.Index).FirstOrDefault();
        }
    }

    static SurfaceKind SurfaceOf(ImportedModel p_Model, ImportedPart p_Part) => p_Part.States[0].Piece is { } s_Piece ? p_Model.Pieces[s_Piece].Surface : SurfaceKind.Unknown;

    static ReferenceObjectData Reference((GUID Partition, GUID Instance) p_Blueprint, Vector3 p_At) => new()
    {
        IndexInBlueprint = ushort.MaxValue, IsEventConnectionTarget = 3, IsPropertyConnectionTarget = 3, BlueprintTransform = Transform(p_At),
        Blueprint = new(p_Blueprint.Partition, p_Blueprint.Instance), CastSunShadowEnable = true,
    };

    static LinearTransform Transform(Vector3 p_At) => new()
    {
        right = new Vec3 { x = 1 }, up = new Vec3 { y = 1 }, forward = new Vec3 { z = 1 }, trans = new Vec3 { x = p_At.X, y = p_At.Y, z = p_At.Z },
    };
}
