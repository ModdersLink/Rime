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
    sealed class Resource(string p_ResourceName, byte[] p_Data, ResourceType p_Type, byte[] p_Meta) : IResourceObject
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

    sealed class Partition(byte[] p_Data, string p_Bundle) : IObjectVariant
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
        if (p_Args.Length != 2)
        {
            Console.Error.WriteLine("Usage: Rime.Authoring asset.json output-directory");
            return 2;
        }
        try
        {
            using var s_Input = File.OpenRead(p_Args[0]);
            var s_Asset = JsonSerializer.Deserialize<Asset>(s_Input, JsonSerializerOptions.Web)
                ?? throw new InvalidDataException("Empty asset document.");
            Build(s_Asset, Path.GetFullPath(p_Args[1]));
            return 0;
        }
        catch (Exception s_Error)
        {
            Console.Error.WriteLine(s_Error.GetBaseException().Message);
            return 1;
        }
    }

    static void Build(Asset p_Asset, string p_Output)
    {
        if (string.IsNullOrWhiteSpace(p_Asset.Id) || string.IsNullOrWhiteSpace(p_Asset.Name) ||
            p_Asset.Name.Split('/').Any(s => s is "" or "." or "..") || p_Asset.Name.Contains('\\'))
            throw new InvalidDataException("Use an asset ID and a relative game path with forward slashes.");
        if (p_Asset.Bones?.Length > 0 || p_Asset.Clips?.Length > 0)
            throw new InvalidDataException("This writer supports rigid assets only. Bones and clips require an animation writer.");

        var s_Codec = new MeshSetCodec();
        var s_Mesh = Geometry.Mesh(p_Asset, p_Asset.Name + "_Mesh");
        var s_MeshPartition = Partitions.Mesh(p_Asset, s_Mesh);
        var s_PhysicsName = p_Asset.Name + "_Physics_0_Win32";
        var s_Model = Partitions.Model(p_Asset, s_MeshPartition, s_PhysicsName);
        var s_Name = "rime_" + s_Model.PartitionGuid.ToString().Replace("-", "");
        var s_BundleName = "win32/" + s_Name;
        var s_Bundle = BundleBuilder.Create(s_BundleName);
        var s_Payload = s_Codec.Encode(s_Mesh);
        s_Bundle.WithResource(s_Mesh.Name, new Resource(s_Mesh.Name, s_Payload.Data, ResourceType.MeshSet, s_Payload.Meta));
        if (p_Asset.Colliders.Length != 0)
        {
            var s_Data = Geometry.Collision(p_Asset);
            var s_Meta = HavokResourceCookie.Of(s_Data).ToArray();
            s_Bundle.WithResource(s_PhysicsName, new Resource(s_PhysicsName, s_Data, ResourceType.HavokPhysicsData, s_Meta));
        }

        foreach (var s_Partition in new[] { s_Model, s_MeshPartition })
            s_Bundle.WithPartition(s_Partition.Name, new Partition(Partitions.Encode(s_Partition), s_BundleName));

        System.Reflection.Assembly.Load("RimeLib.Content.Frostbite2_0");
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
            Mod.Write(s_Stage.FullName, s_Name, s_Model);
            var s_Warnings = s_Builder.Warnings.ToList();
            s_Warnings.Add("MP_Subway client preview only. Uses the level shader and RGB colors. No custom shader graphs or transparency.");
            if (p_Asset.Materials.Any(p_Value => !string.IsNullOrEmpty(p_Value.Texture)))
                s_Warnings.Add("PNG textures are not included. The level shader supplies its original textures.");
            s_Warnings.Add("All parts and boxes form a single fixed prop. Support flags, destruction and server physics are unavailable.");

            var s_Report = new
            {
                p_Asset.Id,
                p_Asset.Revision,
                Bundle = s_BundleName,
                Blueprint = s_Model.Name,
                PartitionGuid = s_Model.PartitionGuid.ToString(),
                InstanceGuid = s_Model.PrimaryInstanceGuid.ToString(),
                Mesh = s_Mesh.Name,
                Subsets = s_Mesh.Lods[0].Subsets.Count,
                Boxes = p_Asset.Colliders.Length,
                Dependencies = new[] { Partitions.Shader, "MeshLodGroup 64991a4a-4c5e-11de-b1f5-fe435f0a1d8f" },
                Files = new[] { s_Base + ".sb", s_Base + ".toc", "ext/Shared/__init__.lua", "ext/Client/__init__.lua", "mod.json" },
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
                if (s_Mesh.Lods[0].Subsets.Any(s => s_Codec.DeclarationHash(s) != 0xc83353e0))
                    throw new InvalidDataException("Vertex layout does not match the MP_Subway shader.");
                if (s_Mesh.Name != p_Model.Name || !s_Mesh.EmbeddedData.AsSpan().SequenceEqual(p_Model.EmbeddedData))
                    throw new InvalidDataException("Mesh data changed during export.");
            }
            else
            {
                var s_Physics = new HavokPhysicsData();
                s_Physics.Deserialize(s_Data);
                HkPackfile.Read(s_Physics.HavokInstance32);
                HkPackfile.Read(s_Physics.HavokInstance64);
            }
        }
    }
}
