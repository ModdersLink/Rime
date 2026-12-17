using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Havok.Frostbite2_0;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.Havok.Frostbite2_0.Packfile;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Mesh.Frostbite2_0;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace Rime.Authoring;

internal static class Program
{
    internal sealed class Resource(string p_ResourceName, byte[] p_Data, ResourceType p_Type, byte[] p_Meta) : IResourceObject
    {
        public RimeReader GetReader() => new(new MemoryStream(p_Data, false));
        public long GetSize() => p_Data.Length;
        public ResourceType GetResourceType() => p_Type;
        public ResourceRef GetId(string? p_Name = null) => new(p_Name ?? p_ResourceName, this);

        public bool TryGetMeta([NotNullWhen(true)] out byte[]? p_Result)
        {
            p_Result = p_Meta;
            return true;
        }
    }

    internal sealed class Partition(byte[] p_Data, string p_Bundle) : IObjectVariant
    {
        public RimeReader GetReader() => new(new MemoryStream(p_Data, false));
        public long GetSize() => p_Data.Length;
        public Sha1? GetSha1() => null;
        public bool Cas => false;
        public string GetContainedSuperbundle() => p_Bundle;
        public string GetContainedBundle() => p_Bundle;
    }

    static int Main(string[] p_Args)
    {
        if (p_Args is ["--project", "asset" or "edit" or "build" or "package"])
            return Project.Run(p_Args[1]);

        if (p_Args.Length is < 2 or > 4)
        {
            Console.Error.WriteLine("Usage: Rime.Authoring asset.json output-directory [game-root [shader-compiler]]");
            return 2;
        }
        try
        {
            using var s_Input = File.OpenRead(p_Args[0]);
            var s_Asset = JsonSerializer.Deserialize<Asset>(s_Input, JsonSerializerOptions.Web)
                ?? throw new InvalidDataException("Empty asset document.");
            Build(s_Asset, Path.GetFullPath(p_Args[1]), p_Args.ElementAtOrDefault(2), p_Args.ElementAtOrDefault(3));
            return 0;
        }
        catch (Exception s_Error)
        {
            Console.Error.WriteLine(s_Error.GetBaseException().Message);
            return 1;
        }
    }

    internal static void Build(Asset p_Asset, string p_Output, string? p_Game, string? p_Compiler)
    {
        if (string.IsNullOrWhiteSpace(p_Asset.Id) || string.IsNullOrWhiteSpace(p_Asset.Name) ||
            p_Asset.Name.Split('/').Any(s => s is "" or "." or "..") || p_Asset.Name.Contains('\\'))
            throw new InvalidDataException("Use an asset ID and a relative game path with forward slashes.");
        var s_Codec = new MeshSetCodec();
        var s_Mesh = Geometry.Mesh(p_Asset, p_Asset.Name + "_Mesh");
        var s_MeshPartition = Partitions.Mesh(p_Asset, s_Mesh);
        var s_PhysicsName = p_Asset.Name + "_Physics_0_Win32";
        var s_Model = Partitions.Model(p_Asset, s_MeshPartition, s_PhysicsName);
        var s_Animation = p_Asset.Bones?.Length > 0 ? Animation.Build(p_Asset, s_Model) : null;
        var s_Name = "rime_" + s_Model.PartitionGuid.ToString().Replace("-", "");
        var s_BundleName = "win32/" + s_Name;
        var s_Bundle = BundleBuilder.Create(s_BundleName);
        var s_Payload = s_Codec.Encode(s_Mesh);
        s_Bundle.WithResource(s_Mesh.Name, new Resource(s_Mesh.Name, s_Payload.Data, ResourceType.MeshSet, s_Payload.Meta));
        if (PhysicsAssets.HasCollision(p_Asset))
        {
            var s_Data = Geometry.Collision(p_Asset);
            var s_Meta = HavokResourceCookie.Of(s_Data).ToArray();
            var s_Type = PhysicsAssets.IsBreakable(p_Asset)
                ? ResourceType.HavokDestructionPhysicsData : ResourceType.HavokPhysicsData;
            s_Bundle.WithResource(s_PhysicsName, new Resource(s_PhysicsName, s_Data, s_Type, s_Meta));
        }

        var s_Partitions = new List<DatabasePartition> { s_Model, s_MeshPartition };
        if (s_Animation != null)
        {
            s_Partitions.AddRange([s_Animation.Skeleton, s_Animation.Set]);
            var s_Set = s_Animation.Set.Name;
            s_Bundle.WithResource(s_Set, new Resource(s_Set, s_Animation.Bank, ResourceType.AssetBank, new byte[16]));
            if (p_Asset.Colliders.Any(s => s.Bone != null && s.BoneCollision))
                s_Partitions.Add(PhysicsAssets.BoneCollision(p_Asset, s_Animation.Skeleton));
            if (p_Asset.Colliders.Any(s => s.Ragdoll != null))
            {
                var s_Ragdoll = PhysicsAssets.Ragdoll(p_Asset);
                var s_Key = s_Ragdoll.Partition.Name;
                s_Partitions.Add(s_Ragdoll.Partition);
                s_Bundle.WithResource(s_Key, new Resource(s_Key, s_Ragdoll.Data, ResourceType.RagdollResource, s_Ragdoll.Meta));
            }
        }

        foreach (var s_Partition in s_Partitions)
            s_Bundle.WithPartition(s_Partition.Name, new Partition(Partitions.Encode(s_Partition), s_BundleName));

        System.Reflection.Assembly.Load("RimeLib.Content.Frostbite2_0");
        Materials.Add(p_Asset, s_Bundle, s_BundleName, p_Game, p_Compiler);
        var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2_0, s_BundleName).WithBundle(s_Bundle.Build());
        Directory.CreateDirectory(p_Output);
        var s_Stage = Directory.CreateDirectory(Path.Combine(p_Output, Path.GetRandomFileName()));
        try
        {
            var s_Base = "sb/Win32/" + s_Name;
            var s_Path = Path.Combine(s_Stage.FullName, s_Base);
            Directory.CreateDirectory(Path.GetDirectoryName(s_Path)!);
            using (var s_Data = File.Create(s_Path + ".sb"))
            using (var s_Toc = File.Create(s_Path + ".toc"))
                s_Builder.Build(s_Data, s_Toc);

            Verify(s_Path, s_Bundle, s_Mesh);
            Mod.Write(s_Stage.FullName, s_Name, s_Model, p_Asset.Editor?.Placement, s_Animation?.Conditions ?? []);
            var s_Warnings = s_Builder.Warnings.ToList();
            var s_Report = new
            {
                p_Asset.Id,
                p_Asset.Revision,
                Bundle = s_BundleName,
                Blueprint = s_Model.Name,
                PartitionGuid = s_Model.PartitionGuid.ToString(),
                InstanceGuid = s_Model.PrimaryInstanceGuid.ToString(),
                Conditions = s_Animation?.Conditions ?? [],
                Mesh = s_Mesh.Name,
                Subsets = s_Mesh.Lods[0].Subsets.Count,
                Kind = s_Mesh.Kind.ToString(),
                Colliders = p_Asset.Colliders.Length,
                Bones = p_Asset.Bones?.Length ?? 0,
                Clips = p_Asset.Clips?.Length ?? 0,
                Resources = s_Bundle.GetResources().Keys,
                Dependencies = new[] { Partitions.Shader, "MeshLodGroup 64991a4a-4c5e-11de-b1f5-fe435f0a1d8f" },
                Files = new[] { s_Base + ".sb", s_Base + ".toc", "ext/Shared/__init__.lua", "mod.json" },
                Warnings = s_Warnings
            };
            var s_Json = JsonSerializer.Serialize(s_Report, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
            foreach (var s_File in s_Report.Files)
            {
                var s_Target = Path.Combine(p_Output, s_File);
                Directory.CreateDirectory(Path.GetDirectoryName(s_Target)!);
                File.Copy(Path.Combine(s_Stage.FullName, s_File), s_Target, true);
            }
            File.WriteAllText(Path.Combine(p_Output, "build.json"), s_Json);
            Console.WriteLine(s_Json);
        }
        finally
        {
            s_Stage.Delete(true);
        }
    }

    static byte[] Read(IReadableObject p_Object)
    {
        using var s_Reader = p_Object.GetReader();
        return s_Reader.ReadBytes(checked((int)p_Object.GetSize()));
    }

    static void Verify(string p_Path, BundleBuilder p_Builder, MeshSetModel p_Model)
    {
        using var s_TocReader = new RimeReader(File.OpenRead(p_Path + ".toc"));
        var s_Toc = new TableOfContents<SuperbundleLayout>(s_TocReader);
        var s_Entry = new SuperbundleEntry(s_Toc.Layout.Bundles.Single().Id, p_Path, s_Toc);
        using var s_Reader = new RimeReader(File.OpenRead(p_Path + ".sb"), Endianness.BigEndian);
        var s_Info = s_Toc.Layout.Bundles.Single();
        s_Reader.Seek(s_Info.Offset, SeekOrigin.Begin);
        var s_Bundle = new BundleManifest(s_Reader, s_Entry, s_Info, false);
        if (s_Bundle.Ebx.Count != p_Builder.GetPartitions().Count || s_Bundle.Resources.Count != p_Builder.GetResources().Count)
            throw new InvalidDataException("The generated bundle is incomplete.");

        foreach (var s_Partition in s_Bundle.Ebx)
        {
            using var s_Ebx = new EbxReader();
            var s_Data = Read(s_Partition);
            var s_Decoded = s_Ebx.ParsePartition(s_Partition.Name, new Partition(s_Data, s_Info.Id));
            if (!s_Decoded.InstanceMap.ContainsKey(s_Decoded.PrimaryInstanceGuid) ||
                !s_Data.AsSpan().SequenceEqual(Read(p_Builder.GetPartitions()[s_Partition.Name])))
                throw new InvalidDataException($"Partition readback failed for {s_Partition.Name}.");
        }
        foreach (var s_Resource in s_Bundle.Resources)
        {
            var s_Data = Read(s_Resource);
            var s_Source = p_Builder.GetResources()[s_Resource.Name];
            if (!s_Source.TryGetMeta(out var s_Meta) || !s_Meta.AsSpan().SequenceEqual(s_Resource.ResourceMeta) ||
                !s_Data.AsSpan().SequenceEqual(Read(s_Source)) || s_Resource.ResourceType != (uint)s_Source.GetResourceType())
                throw new InvalidDataException($"Resource readback failed for {s_Resource.Name}.");

            if (s_Source.GetResourceType() == ResourceType.MeshSet)
            {
                var s_Codec = new MeshSetCodec();
                var s_Mesh = s_Codec.Decode(new MeshSetPayload(s_Data, s_Meta));
                var s_Expected = p_Model.Kind switch
                {
                    MeshKind.Composite => Geometry.CompositeHash,
                    MeshKind.Skinned => Geometry.SkinHash,
                    _ => 0xc83353e0u
                };
                if (s_Mesh.Kind != p_Model.Kind || s_Mesh.Lods[0].Subsets.Any(s => s_Codec.DeclarationHash(s) != s_Expected))
                    throw new InvalidDataException("Vertex layout does not match the MP_Subway shader.");
                if (s_Mesh.Name != p_Model.Name || !s_Mesh.EmbeddedData.AsSpan().SequenceEqual(p_Model.EmbeddedData))
                    throw new InvalidDataException("Mesh data changed during export.");
            }
            else if (s_Source.GetResourceType() == ResourceType.RagdollResource)
            {
                var s_Length = BitConverter.ToInt32(s_Meta);
                HkPackfile.ReadStandalone(s_Data[..s_Length]);
                HkPackfile.ReadStandalone(s_Data[s_Length..]);
            }
            else if (s_Source.GetResourceType() is ResourceType.HavokPhysicsData or ResourceType.HavokDestructionPhysicsData)
            {
                var s_Physics = new HavokPhysicsData();
                s_Physics.Deserialize(s_Data);
                HkPackfile.Read(s_Physics.HavokInstance32);
                HkPackfile.Read(s_Physics.HavokInstance64);
            }
        }
    }
}
