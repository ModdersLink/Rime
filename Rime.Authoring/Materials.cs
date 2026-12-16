using System.Numerics;
using fb;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using GUID = RimeLib.Frostbite.Core.GUID;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization;
using RimeLib.Texture.Frostbite2_0;
using RimeLib.Texture.Images;

namespace Rime.Authoring;

internal static class Materials
{
    static bool NeedsSurface(Asset p_Asset, Material p_Material) =>
        p_Asset.Bones is { Length: > 0 } || PhysicsAssets.IsBreakable(p_Asset) ||
        p_Material.Texture != null || p_Asset.Editor?.Sources?.ContainsKey(p_Material.Id) == true;

    static string Name(Asset p_Asset, Material p_Material) =>
        $"{p_Asset.Name}/materials/{Partitions.Id(p_Asset, "material/" + p_Material.Id)}".ToLowerInvariant();

    static CtrRef<T> Reference<T>(Asset p_Asset, string p_Key) where T : DataContainer =>
        new(Partitions.Id(p_Asset, p_Key), Partitions.Id(p_Asset, p_Key + "/root"));

    static TextureShaderParameter Texture(Asset p_Asset, Material p_Material) => new()
    {
        ParameterName = "Diffuse",
        Value = Reference<TextureBaseAsset>(p_Asset, "texture/" + p_Material.Id)
    };

    internal static void Configure(Asset p_Asset, Material p_Material, MeshMaterial p_Instance)
    {
        var s_Shader = p_Instance.Shader;
        s_Shader.Shader = NeedsSurface(p_Asset, p_Material)
            ? Reference<SurfaceShaderBaseAsset>(p_Asset, "shader/" + p_Material.Id)
            : new(new GUID("03b9c9cf-65c3-11e0-8e8e-a8167079b429"), new GUID("6c70f451-129e-f3fd-4afb-82e81388d5a8"));

        // The graph already contains its color nodes. Color remains an instance multiplier.
        float[] s_Color = p_Asset.Editor?.Sources?.ContainsKey(p_Material.Id) == true
            ? [1, 1, 1, 1]
            : p_Asset.Editor?.Colors?.GetValueOrDefault(p_Material.Id) ?? p_Material.Color;
        if (s_Color.Length < 3)
            throw new InvalidDataException($"Missing color for {p_Material.Name}.");

        s_Shader.VectorParameters.Add(new VectorShaderParameter
        {
            ParameterName = "Color",
            ParameterType = ShaderParameterType.ShaderParameterType_Color,
            Value = new Vec4 { x = s_Color[0], y = s_Color[1], z = s_Color[2], w = s_Color.Length > 3 ? s_Color[3] : 1 }
        });
        if (p_Material.Texture != null)
            s_Shader.TextureParameters.Add(Texture(p_Asset, p_Material));
    }

    static void ReadMipChain(TextureImage p_Image, Stream p_Stream)
    {
        static float Linear(float p_Srgb) => p_Srgb <= 0.04045f
            ? p_Srgb / 12.92f : MathF.Pow((p_Srgb + 0.055f) / 1.055f, 2.4f);
        static byte Srgb(float p_Linear)
        {
            var s_Value = p_Linear <= 0.0031308f
                ? 12.92f * p_Linear : 1.055f * MathF.Pow(p_Linear, 1 / 2.4f) - 0.055f;
            return (byte)MathF.Round(s_Value * 255);
        }

        var s_Linear = Enumerable.Range(0, 256).Select(i => Linear(i / 255f)).ToArray();
        p_Image.MipCount = 1 + BitOperations.Log2((uint)Math.Max(p_Image.Width, p_Image.Height));
        var s_Data = p_Image.Data = new byte[p_Image.DataSize()];
        var s_Write = checked((int)p_Image.MipSize(0));
        p_Stream.ReadExactly(s_Data.AsSpan(0, s_Write));
        var s_Start = 0;
        var s_Width = p_Image.Width;
        var s_Height = p_Image.Height;
        for (var i = 1; i < p_Image.MipCount; i++)
        {
            var s_Next = s_Write;
            var s_W = TextureImage.Level(p_Image.Width, i);
            var s_H = TextureImage.Level(p_Image.Height, i);
            for (var y = 0; y < s_H; y++)
            for (var x = 0; x < s_W; x++)
            {
                var s_Sum = Vector4.Zero;
                var s_Count = 0;
                // Include the last row and column of odd-sized images.
                for (var v = y * s_Height / s_H; v < (y + 1) * s_Height / s_H; v++)
                for (var u = x * s_Width / s_W; u < (x + 1) * s_Width / s_W; u++)
                {
                    var j = s_Start + (v * s_Width + u) * 4;
                    s_Sum += new Vector4(s_Linear[s_Data[j]], s_Linear[s_Data[j + 1]], s_Linear[s_Data[j + 2]], s_Data[j + 3]);
                    s_Count++;
                }
                var s_Color = s_Sum / s_Count;
                s_Data[s_Write++] = Srgb(s_Color.X);
                s_Data[s_Write++] = Srgb(s_Color.Y);
                s_Data[s_Write++] = Srgb(s_Color.Z);
                s_Data[s_Write++] = (byte)MathF.Round(s_Color.W);
            }
            s_Start = s_Next;
            s_Width = s_W;
            s_Height = s_H;
        }
    }

    static void AddTexture(BundleBuilder p_Bundle, string p_Name, GUID p_Chunk, string p_File)
    {
        using var s_Reader = new BinaryReader(File.OpenRead(p_File));
        var s_Image = new TextureImage
        {
            Kind = TextureKind.Texture2D,
            Format = TexturePixelFormat.Argb8888,
            Options = TextureOptions.SrgbGamma | TextureOptions.NoSkipMip,
            Width = s_Reader.ReadInt32(),
            Height = s_Reader.ReadInt32(),
            ChunkId = p_Chunk
        };
        ReadMipChain(s_Image, s_Reader.BaseStream);
        var s_Codec = new TextureCodec();
        var s_Data = s_Codec.Encode(s_Image, p_Name);
        var s_Decoded = s_Codec.Decode(p_Name, s_Data.Header, s_Data.Chunk);
        if (!s_Decoded.Data.AsSpan().SequenceEqual(s_Image.Data) || !s_Decoded.ChunkId.Equals(p_Chunk))
            throw new InvalidDataException($"Texture readback failed for {p_Name}.");
        p_Bundle.WithChunk(p_Chunk, new MemoryChunk(s_Data.Chunk, null, unchecked((int)Utils.HashQuickLowerCase(p_Name))));
        p_Bundle.WithResource(p_Name, new Program.Resource(p_Name, s_Data.Header, ResourceType.DxTexture, new byte[16]));
    }

    internal static void Add(Asset p_Asset, BundleBuilder p_Bundle, string p_BundleName, string? p_Game, string? p_Compiler)
    {
        DatabasePartition Create(string p_Key, fb.Asset p_Root)
        {
            var s_Partition = new DatabasePartition
            {
                Name = p_Root.Name,
                PartitionGuid = Partitions.Id(p_Asset, p_Key),
                PrimaryInstanceGuid = Partitions.Id(p_Asset, p_Key + "/root")
            };
            s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, p_Root);
            return s_Partition;
        }

        void Write(DatabasePartition p_Partition) => p_Bundle.WithPartition(p_Partition.Name,
            new Program.Partition(Partitions.Encode(p_Partition), p_BundleName));

        var s_Variations = new MeshVariationDatabase { Name = p_BundleName + "/meshvariationdb_win32" };
        var s_Partition = Create("variations", s_Variations);
        var s_Entry = new MeshVariationDatabaseEntry
        {
            Mesh = new(Partitions.Id(p_Asset, "mesh"), Partitions.Id(p_Asset, "rigid"))
        };
        var s_EntryId = Partitions.Id(p_Asset, "variations/entry");
        s_Partition.InstanceMap.Add(s_EntryId, s_Entry);
        s_Variations.Entries.Add(new CtrRef<MeshVariationDatabaseEntry>(s_Partition.PartitionGuid, s_EntryId));
        foreach (var s_Material in p_Asset.Materials)
        {
            var s_Row = new MeshVariationDatabaseMaterial
            {
                Material = new(Partitions.Id(p_Asset, "mesh"), Partitions.Id(p_Asset, "material/" + s_Material.Id))
            };
            if (s_Material.Texture != null)
                s_Row.TextureParameters.Add(Texture(p_Asset, s_Material));
            s_Entry.Materials.Add(s_Row);
        }
        Write(s_Partition);

        var s_Materials = p_Asset.Materials.Where(m => NeedsSurface(p_Asset, m)).ToArray();
        if (s_Materials.Length == 0)
            return;
        if (p_Game == null || !File.Exists(p_Compiler))
            throw new InvalidDataException("A textured, animated, breakable or graph material requires the game directory and the shader compiler.");

        var s_Directory = Directory.CreateTempSubdirectory("rime-material-");
        try
        {
            var s_Jobs = new ShaderCompiler(s_Directory.FullName, p_Game, p_Compiler);
            var s_Textures = new Dictionary<Material, string>();
            foreach (var s_Material in s_Materials)
            {
                var s_Name = Name(p_Asset, s_Material);
                Write(Create("shader/" + s_Material.Id, new ShaderGraph { Name = s_Name, MaxSubMaterialCount = 1, GammaCorrectionEnable = true }));
                s_Jobs.Surface(s_Name, p_Asset.Editor?.Sources?.GetValueOrDefault(s_Material.Id));
                if (s_Material.Texture != null)
                    s_Textures.Add(s_Material, s_Jobs.Texture(s_Material.Texture));
            }

            var s_Data = s_Jobs.Compile(p_Asset);
            var s_DbName = p_BundleName + "/shaderdb";
            p_Bundle.WithResource(s_DbName, new Program.Resource(s_DbName, s_Data, ResourceType.IShaderDatabase, new byte[16]));
            foreach (var (s_Material, s_File) in s_Textures)
            {
                var s_Name = Name(p_Asset, s_Material) + "_d";
                Write(Create("texture/" + s_Material.Id, new TextureAsset { Name = s_Name }));
                AddTexture(p_Bundle, s_Name, Partitions.Id(p_Asset, "chunk/" + s_Material.Id), s_File);
            }
        }
        finally
        {
            s_Directory.Delete(true);
        }
    }
}
