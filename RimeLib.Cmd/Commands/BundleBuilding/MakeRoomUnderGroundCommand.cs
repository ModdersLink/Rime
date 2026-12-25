using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Havok;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Terrain.Resources;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Has a converted terrain collide below the rooms and tunnels the level has under its ground, which Frostbite 2 takes for solid. What
    /// is drawn stays. The surface above them stays solid by collision of its own, with the ground's materials.
    /// </summary>
    [CommandDescription("Has a converted terrain collide below the rooms and tunnels the level has under its ground, and gives the surface above them collision of its own. For a level's bundle, after all its others.")]
    public class MakeRoomUnderGroundCommand : Command
    {
        /// <summary>How many squares of the ground along a side one object has the surface of: few enough for the vertices a mesh can number.</summary>
        private const int c_Side = 128;

        [CommandArgument(Description = "The bundle's terrain, e.g. levels/mp_prison/mp_prison_terrain_8k/mp_prison_terrain_8k. The game's physics reads the ground from this resource, and draws it from its .visual one.")]
        public string? Terrain { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Bundle = (BundleBuildingContext)p_Context;
            var s_Sb = (SbBuildingContext)s_Bundle.Parent!;
            if (Require<ITerrainPhysics>(s_Sb.EngineType, p_Writer) is not { } s_Physics || Require<ITerrainCodec>(s_Sb.EngineType, p_Writer) is not { } s_Codec
                || Require<IHavokObjectModel>(s_Sb.EngineType, p_Writer) is not { } s_Model || Require<IHavokConverter>(s_Sb.EngineType, p_Writer) is not { } s_Havok)
                return false;

            var s_Name = (Terrain ?? "").ToLowerInvariant();
            var s_Resources = new Dictionary<string, IResourceObject>(StringComparer.OrdinalIgnoreCase);
            foreach (var (s_Resource, s_Object) in s_Sb.GetBuiltBundles().SelectMany(p_B => p_B.Resources).Concat(s_Bundle.GetResources()))
                s_Resources[s_Resource] = s_Object;
            if (!s_Resources.TryGetValue(s_Name, out var s_Terrain) || !s_Resources.TryGetValue(s_Physics.TreeOf(s_Terrain.ReadAll()), out var s_TreeObject))
            {
                p_Writer.WriteLine($"The bundle has no terrain '{Terrain}' with a streaming tree.");
                return false;
            }

            var s_Tree = s_TreeObject.ReadAll();
            var s_Chunks = s_Bundle.GetChunks();
            var s_Layers = s_Codec.Decode(s_Tree, p_Id => s_Chunks.TryGetValue(p_Id, out var s_Chunk) ? s_Chunk.ReadAll() : null);
            var s_Shapes = new Dictionary<string, List<(Vector3 A, Vector3 B, Vector3 C)>>(StringComparer.OrdinalIgnoreCase);
            var s_Unread = new SortedSet<string>(StringComparer.Ordinal);

            List<(Vector3 A, Vector3 B, Vector3 C)> Shape(string p_Asset)
            {
                if (s_Shapes.TryGetValue(p_Asset, out var s_Known))
                    return s_Known;

                s_Known = [];
                try
                {
                    // The source's where there is one: what a converted group places is not read back from it.
                    var s_Read = s_Sb.SourceShapes.TryGetValue(p_Asset.ToLowerInvariant(), out var s_Source) ? s_Source()
                        : s_Resources.TryGetValue(p_Asset, out var s_Resource) ? s_Havok.ReadCollision(s_Resource.ReadAll()).Shapes : [];
                    s_Known = s_Read.SelectMany(p_S => p_S.Surface()).ToList();
                    if (s_Known.Count == 0)
                        s_Unread.Add($"{p_Asset}: no surface in {s_Read.Count} shape(s)");
                }
                catch (Exception s_Ex) when (s_Ex is NotSupportedException or InvalidDataException)
                {
                    s_Unread.Add($"{p_Asset}: {s_Ex.Message}");
                }
                return s_Shapes[p_Asset] = s_Known;
            }

            var s_Rooms = new GroundRooms(s_Layers.Height!, s_Sb.Collision.SelectMany(p_C =>
            {
                var s_Mirrored = p_C.World.GetDeterminant() < 0;
                return Shape(p_C.Asset).Select(p_T =>
                {
                    var (a, b, c) = (Vector3.Transform(p_T.A, p_C.World), Vector3.Transform(p_T.B, p_C.World), Vector3.Transform(p_T.C, p_C.World));
                    return s_Mirrored ? (a, c, b) : (a, b, c);
                });
            }), s_Sb.Spawns);
            foreach (var s_Line in s_Unread)
                p_Writer.WriteLine($"ROOMS without {s_Line}");
            // Without the floors and walls of a room it is not found, and soldiers in it die.
            if (s_Unread.Count > 0)
                p_Writer.WriteLine($"WARNING: the collision of {s_Unread.Count} of {s_Shapes.Count} physics assets the level places could not be read, so rooms they make up may be missing.");
            if (s_Rooms.Lowered.Count == 0)
            {
                p_Writer.WriteLine($"ROOMS none under the ground of {s_Name}");
                return true;
            }

            // The world part the terrain is in; the game mode's come and go.
            var s_World = s_Sb.ConvertedPartitions.Values.FirstOrDefault(p_P => p_P.Instances.Any(p_I => p_I.GetType().Name == "TerrainEntityData"))?.Name.ToLowerInvariant();
            if (s_World == null || !BundlePartitionVariant.All(s_Bundle).TryGetValue(s_World, out var s_Variant))
            {
                p_Writer.WriteLine($"ROOMS left as they are: no converted partition of the bundle places '{Terrain}'.");
                return true;
            }

            var s_Part = s_Sb.Partitions.Reader.FromPartitionObject(s_World, s_Variant);
            var s_Conversion = PartitionConversion.Between(s_Sb.EngineType, s_Sb.EngineType);
            var s_Placed = new List<(string Name, DatabasePartitionBase Object, string Physics, byte[] Data)>();
            foreach (var s_Tile in s_Rooms.Surface().GroupBy(p_T => (X: p_T.Sample % s_Layers.Height!.Width / c_Side, Z: p_T.Sample / s_Layers.Height.Width / c_Side)))
            {
                var s_New = $"{s_World}_ground_{s_Tile.Key.X}_{s_Tile.Key.Z}";
                if (s_Conversion.PlaceCollision(s_Part, s_Sb.ConvertedPartitions.Values, s_New, PartitionConversion.Derived(s_Part.PartitionGuid, $"Ground/{s_Tile.Key.X}/{s_Tile.Key.Z}")) is not var (s_Object, s_Resource))
                {
                    p_Writer.WriteLine($"ROOMS left as they are: '{s_World}' holds no objects, or the level has no mesh one of them could have.");
                    return true;
                }
                s_Placed.Add((s_New, s_Object, s_Resource.ToLowerInvariant(), Surface(s_Model, s_Tile.ToList(), s_Layers)));
            }

            var s_Own = s_Name + "_physics.streamingtree";
            s_Bundle.AddGeneratedResource(s_Own, s_Physics.Tree(s_Tree, s_Rooms.HeightAt), s_TreeObject.GetResourceType(), null);
            s_Bundle.RemoveResource(s_Name);
            s_Bundle.AddGeneratedResource(s_Name, s_Physics.Terrain(s_Own), s_Terrain.GetResourceType(), s_Terrain.TryGetMeta(out var s_Meta) ? s_Meta : null);
            s_Bundle.ReplacePartition(s_World, s_Sb.Partitions.Writer.ToBytes(s_Part));
            foreach (var (s_Partition, s_Object, s_Resource, s_Data) in s_Placed)
            {
                s_Bundle.AddRawPartitionBytes(s_Partition, s_Sb.Partitions.Writer.ToBytes(s_Object));
                s_Bundle.AddGeneratedResource(s_Resource, s_Data, ResourceType.HavokPhysicsData, s_Model.Meta(s_Data));
            }
            p_Writer.WriteLine(FormattableString.Invariant($"ROOMS {s_Rooms.Count}, {s_Rooms.Area:0} m2 of floor under the ground of {s_Name}: {s_Rooms.Lowered.Count} samples of its physics put below them, the surface above in {s_Placed.Count} object(s)"));
            return true;
        }

        /// <summary>The physics resource of a part of the surface: triangles without a thickness, each with the ground's material.</summary>
        private static byte[] Surface(IHavokObjectModel p_Model, List<(Vector3 A, Vector3 B, Vector3 C, int Sample)> p_Triangles, TerrainLayers p_Layers)
        {
            var s_Shape = new hkpCollisionShape { Kind = "mesh" };
            var s_Vertices = new Dictionary<Vector3, int>();
            var s_Materials = new List<uint>();
            int Vertex(Vector3 p_At)
            {
                if (!s_Vertices.TryGetValue(p_At, out var s_Index))
                {
                    s_Vertices[p_At] = s_Index = s_Vertices.Count;
                    s_Shape.Vertices.Add(p_At);
                }
                return s_Index;
            }

            foreach (var (a, b, c, _) in p_Triangles)
            {
                var s_Material = MaterialAt(p_Layers.Material, (a + c) / 2);
                if (!s_Materials.Contains(s_Material))
                    s_Materials.Add(s_Material);
                s_Shape.Indices.AddRange([Vertex(a), Vertex(b), Vertex(c)]);
                s_Shape.Triangles.Add((0, (uint)s_Materials.IndexOf(s_Material)));
            }
            return p_Model.Write([s_Shape], [(s_Shape.Vertices.Aggregate(Vector3.Min), s_Shape.Vertices.Aggregate(Vector3.Max), 0)], s_Materials);
        }

        private static uint MaterialAt(TerrainImage? p_Materials, Vector3 p_At)
        {
            if (p_Materials == null)
                return 0;

            var (x, z) = ((int)System.Math.Round((p_At.X - p_Materials.MinX) / p_Materials.Spacing), (int)System.Math.Round((p_At.Z - p_Materials.MinZ) / p_Materials.Spacing));
            var s_Index = p_Materials.Samples[System.Math.Clamp(z, 0, p_Materials.Height - 1) * p_Materials.Width + System.Math.Clamp(x, 0, p_Materials.Width - 1)];
            return s_Index == TerrainImage.Background ? p_Materials.BackgroundMaterial ?? 0 : p_Materials.Palette![s_Index];
        }
    }
}
