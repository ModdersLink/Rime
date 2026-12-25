using System.IO.Compression;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace LightBaker;

/// <summary>
/// Writes the grids of a level: a table for the level and for each game mode, and a chunk for each tile. A tile has 32 x 32 columns
/// of cells and is compressed alone: its blocks, the probes and its walls. Equal tiles share a chunk. The form of the files is in
/// docs/formats/light-grid.md.
/// </summary>
/// <param name="p_Folder">Gets the tables, and the chunks in a folder of their own with the bytes of their id as names.</param>
/// <param name="p_Checksum">Of the scene.</param>
/// <param name="p_AirLight">The light far above the ground.</param>
/// <param name="p_IsRequired">The player cannot turn the grid off.</param>
public sealed class GridFile(string p_Folder, Scene p_Scene, uint p_Checksum, GridLight p_AirLight, LampPart[] p_LampParts, WallFile? p_Walls, bool p_IsRequired)
{
    private const uint c_Magic = 0x4452474c;
    private const uint c_Version = 2;
    private const int c_TileCells = 32;
    private const int c_TileBlocks = c_TileCells / 4;
    private const float c_DirectionStep = 1.8f / 127;
    private const float c_Smallest = 1e-9f;

    // The bytes of the sky, of another part of the light, and of what the probe sees
    private const int c_SkySize = 25;
    private const int c_PartSize = 7;
    private const int c_ViewSize = 12;

    /// <summary>The steps of the sun and the lamps that are always on. The other lamps come behind them.</summary>
    private const int c_SteadyParts = GridLight.SunSteps + 1;

    private readonly record struct Tile(int Grid, int X, int Z, int FirstBlock, int Height, int ProbeCount, int FirstPart, int PartCount, int Size, Guid Chunk);

    /// <summary>A direction to the sun, or lamps.</summary>
    private readonly record struct Part(int AreLamps, Vector3 Direction);

    private readonly record struct PartLamp(int Part, Vector3 Position, Vector3 Light)
    {
        public PartLamp(int p_Part, Lamp p_Lamp) : this(p_Part, p_Lamp.Position, p_Lamp.Colour * (p_Lamp.Radius * p_Lamp.Radius)) { }
    }

    /// <param name="Data">Compressed.</param>
    /// <param name="Parts">A bit for each part of the light that the tile has, without the sky.</param>
    private readonly record struct PackedTile(Tile Tile, byte[] Data, uint Parts, int WallSize);

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private record struct Block(ulong Cells, ulong Probes, uint FirstProbe);

    private readonly string m_ChunkFolder = Path.Combine(p_Folder, "chunks");
    private readonly HashSet<string> m_Files = [];

    /// <summary>Deletes the tables of earlier bakes that this one did not write, and the tiles that only they have.</summary>
    public void DeleteOldFiles()
    {
        foreach (var s_File in Directory.GetFiles(p_Folder, "lightgrid*.bin").Concat(Directory.GetFiles(m_ChunkFolder)).Except(m_Files))
            File.Delete(s_File);
    }

    /// <param name="p_Name">Of the table.</param>
    public void Write(string p_Name, IReadOnlyList<ProbeGrid> p_Grids)
    {
        // All tiles at once need as much memory as the garbage of the bake
        GC.Collect();
        var s_Tiles = p_Grids.SelectMany((p_Grid, i) => FindTiles(p_Grid).Select(p_Tile => (Grid: i, p_Tile.X, p_Tile.Z, p_Tile.Cells, p_Tile.Corners)))
            .AsParallel().AsOrdered().Select(p_Tile => PackTile(p_Grids[p_Tile.Grid], p_Tile.Grid, p_Tile.X, p_Tile.Z, p_Tile.Cells, p_Tile.Corners)).ToArray();

        Directory.CreateDirectory(m_ChunkFolder);
        foreach (var s_Tile in s_Tiles)
        {
            var s_Chunk = Path.Combine(m_ChunkFolder, Convert.ToHexStringLower(s_Tile.Tile.Chunk.ToByteArray()));
            m_Files.Add(s_Chunk);
            File.WriteAllBytes(s_Chunk, s_Tile.Data);
        }

        // Tiles with the same parts share a list of them
        var s_FirstParts = new Dictionary<uint, int>();
        var s_PartLists = new List<int>();
        foreach (var s_Tile in s_Tiles)
        {
            if (s_FirstParts.TryAdd(s_Tile.Parts, s_PartLists.Count))
                s_PartLists.AddRange(FindBits(s_Tile.Parts));
        }

        PartLamp[] s_Lamps = [.. p_Scene.SteadyLamps.Select(p_Lamp => new PartLamp(GridLight.SunSteps, p_Lamp)), .. p_LampParts.SelectMany((p_Part, i) => p_Part.Lamps.Select(p_Lamp => new PartLamp(c_SteadyParts + i, p_Lamp)))];
        uint[] s_PaintedNames = [.. Tables.ReadLines("painted.txt").Select(HashName)];

        var s_Table = Path.Combine(p_Folder, p_Name + ".bin");
        m_Files.Add(s_Table);

        using var s_Out = new BinaryWriter(File.Create(s_Table));
        s_Out.Write(c_Magic);
        s_Out.Write(c_Version);
        s_Out.Write(p_Checksum);
        s_Out.Write(p_Scene.Brightness);
        s_Out.Write(p_Grids.Count);
        s_Out.Write(c_SteadyParts + p_LampParts.Length);
        s_Out.Write(s_Lamps.Length);
        s_Out.Write(s_Tiles.Length);
        s_Out.Write(s_PartLists.Count);
        s_Out.Write(p_IsRequired ? 1 : 0);
        s_Out.Write(s_PaintedNames.Length);

        Write(s_Out, p_Grids.Select(p_Grid => p_Grid.CellSize));
        Write(s_Out, Daylight.GetSunSteps(p_Scene.ToSun).Select(p_Direction => new Part(0, p_Direction)));
        Write(s_Out, Enumerable.Repeat(new Part(1, Vector3.Zero), 1 + p_LampParts.Length));
        Write(s_Out, s_Lamps);

        var s_AirLight = PackLight(p_AirLight, new ProbeLight[p_LampParts.Length]);
        Array.Resize(ref s_AirLight, (s_AirLight.Length + 3) / 4 * 4);
        s_Out.Write(s_AirLight);

        Write(s_Out, s_Tiles.Select(p_Tile => p_Tile.Tile with { FirstPart = s_FirstParts[p_Tile.Parts] }));
        Write(s_Out, s_PartLists);
        Write(s_Out, s_PaintedNames);
        if (p_Walls != null)
            Write(s_Out, s_Tiles.Select(p_Tile => p_Tile.WallSize));
    }

    private static void Write<T>(BinaryWriter p_Out, IEnumerable<T> p_Values) where T : unmanaged => p_Out.Write(MemoryMarshal.AsBytes(p_Values.ToArray().AsSpan()));

    /// <summary>The hash of a name in the data of the game, as HashQuickLowerCase of RimeLibLite.</summary>
    private static uint HashName(string p_Name) => p_Name.ToLowerInvariant().Aggregate(5381u, (p_Hash, p_Letter) => p_Hash * 33 ^ p_Letter);

    private static IEnumerable<int> FindBits(uint p_Bits) => Enumerable.Range(0, 32).Where(i => (p_Bits >> i & 1) != 0);

    private static IEnumerable<(int X, int Z, Cell[] Cells, Cell[] Corners)> FindTiles(ProbeGrid p_Grid)
    {
        var s_Cells = p_Grid.Cells.ToLookup(p_Cell => p_Cell.Tile);
        var s_Corners = p_Grid.Probes.Keys.ToLookup(p_Corner => p_Corner.Tile);
        return s_Cells.Concat(s_Corners).Select(p_Group => p_Group.Key).Distinct().Order()
            .Select(p_Key => (p_Key.X, p_Key.Z, s_Cells[p_Key].ToArray(), s_Corners[p_Key].ToArray()));
    }

    private PackedTile PackTile(ProbeGrid p_Grid, int p_GridNumber, int p_X, int p_Z, Cell[] p_Cells, Cell[] p_Corners)
    {
        var s_First = p_Cells.Concat(p_Corners).Min(p_Cell => p_Cell.Y) >> 2;
        var s_Height = (p_Cells.Concat(p_Corners).Max(p_Cell => p_Cell.Y) >> 2) - s_First + 1;
        int BlockOf(Cell p_Cell) => (p_Cell.X >> 2 & 7) + c_TileBlocks * ((p_Cell.Y >> 2) - s_First + s_Height * (p_Cell.Z >> 2 & 7));

        var s_Blocks = new Block[c_TileBlocks * c_TileBlocks * s_Height];
        foreach (var s_Cell in p_Cells)
            s_Blocks[BlockOf(s_Cell)].Cells |= 1ul << s_Cell.NumberInBlock;
        foreach (var s_Corner in p_Corners)
            s_Blocks[BlockOf(s_Corner)].Probes |= 1ul << s_Corner.NumberInBlock;

        var s_Count = 0u;
        foreach (ref var s_Block in s_Blocks.AsSpan())
        {
            s_Block.FirstProbe = s_Count;
            s_Count += (uint)BitOperations.PopCount(s_Block.Probes);
        }

        var s_Corners = p_Corners.OrderBy(p_Corner => (BlockOf(p_Corner), p_Corner.NumberInBlock)).ToArray();
        int NumberOf(Cell p_Corner)
        {
            if (!p_Grid.Probes.ContainsKey(p_Corner))
                return -1;

            var s_Block = s_Blocks[BlockOf(p_Corner)];
            return (int)s_Block.FirstProbe + BitOperations.PopCount(s_Block.Probes & ((1ul << p_Corner.NumberInBlock) - 1));
        }

        var s_Lamps = Array.ConvertAll(p_LampParts, p_Part => Array.ConvertAll(s_Corners, p_Corner => p_Part.Lights[p_GridNumber].GetValueOrDefault(p_Corner)));
        foreach (var s_Lights in s_Lamps.Where(p_Lights => !p_Lights.Any(IsLit)))
            Array.Clear(s_Lights);

        var s_Probes = s_Corners.Select((p_Corner, i) => PackProbe(p_Grid.Probes[p_Corner], Array.ConvertAll(s_Lamps, p_Lights => p_Lights[i]))).ToArray();
        var s_Changes = p_Walls?.FindChanges(p_GridNumber, p_X, p_Z, NumberOf) ?? [];

        // A broken wall can bring a part that the probes do not have yet
        var s_Parts = s_Changes.Aggregate(0u, (p_Parts, p_Change) => p_Parts | p_Change.Parts >> GridLight.SkyParts);
        for (var i = 0; i < c_SteadyParts + p_LampParts.Length; ++i)
        {
            if (s_Probes.Any(p_Probe => HasColour(p_Probe.AsSpan(c_SkySize + i * c_PartSize))))
                s_Parts |= 1u << i;
        }

        int[] s_Kept = [.. FindBits(s_Parts)];
        var s_Walls = p_Walls?.Pack(s_Changes, NumberOf, p_Parts => s_Kept.Index().Aggregate(p_Parts & (1u << GridLight.SkyParts) - 1,
            (p_Bits, p_Part) => p_Bits | (p_Parts >> GridLight.SkyParts + p_Part.Item & 1) << GridLight.SkyParts + p_Part.Index)) ?? [];

        var s_Data = new MemoryStream();
        using (var s_Pack = new ZLibStream(s_Data, CompressionLevel.SmallestSize, true))
        {
            s_Pack.Write(MemoryMarshal.AsBytes(s_Blocks.AsSpan()));
            Pack(s_Pack, s_Probes, 0, c_SkySize);
            foreach (var i in s_Kept)
                Pack(s_Pack, s_Probes, c_SkySize + i * c_PartSize, c_PartSize);

            Pack(s_Pack, s_Probes, c_SkySize + (c_SteadyParts + p_LampParts.Length) * c_PartSize, c_ViewSize);
            s_Pack.Write(s_Walls);
        }

        var s_Bytes = s_Data.ToArray();
        var s_Chunk = SHA1.HashData(s_Bytes)[..16];
        // With the last bit set the game takes the chunk for compressed and unpacks it itself
        s_Chunk[^1] &= 0xfe;
        return new PackedTile(new Tile(p_GridNumber, p_X, p_Z, s_First, s_Height, s_Corners.Length, 0, s_Kept.Length, s_Bytes.Length, new Guid(s_Chunk)), s_Bytes, s_Parts, s_Walls.Length);
    }

    /// <summary>The first byte of all probes, then the second one: this packs better.</summary>
    private static void Pack(Stream p_Out, byte[][] p_Probes, int p_First, int p_Count)
    {
        for (var i = p_First; i < p_First + p_Count; ++i)
            p_Out.Write(Array.ConvertAll(p_Probes, p_Bytes => p_Bytes[i]));
    }

    private static bool HasColour(ReadOnlySpan<byte> p_Part) => (BitConverter.ToUInt32(p_Part) & (1u << 27) - 1) != 0;

    private static bool IsLit(ProbeLight p_Light)
    {
        const float c_SmallestLight = 0.0005f;
        var s_Colour = p_Light.Constant;
        return MathF.Max(s_Colour.X, MathF.Max(s_Colour.Y, s_Colour.Z)) > c_SmallestLight;
    }

    private static byte[] PackProbe(Probe p_Probe, ProbeLight[] p_Lamps) => [.. PackLight(p_Probe.Light!, p_Lamps), .. BitConverter.GetBytes(p_Probe.Visibility)];

    /// <summary>
    /// A colour of 32 bits for each part and one direction for all colours, as a share of the brightness. The parts for the axes of
    /// the sky are shares of its constant part.
    /// </summary>
    /// <param name="p_Lamps">The light of each <see cref="LampPart"/>.</param>
    private static byte[] PackLight(GridLight p_Light, ProbeLight[] p_Lamps)
    {
        var s_Bytes = new List<byte>();
        var s_SkyColour = UnpackColour(PackColour(p_Light.Parts[0].Constant));

        for (var i = 0; i < p_Light.Parts.Length; ++i)
        {
            if (i is > 0 and < GridLight.SkyParts)
            {
                var s_Colour = p_Light.Parts[i].Constant;
                var s_Direction = GridLight.GetBrightness(p_Light.Parts[i]).AsVector3();
                AddBytes(s_Bytes, s_Colour / Vector3.Max(s_SkyColour, new Vector3(c_Smallest)), 1.0f / 127);
                AddBytes(s_Bytes, s_Direction / MathF.Max(Vector3.Dot(s_SkyColour, GridLight.Luma), c_Smallest), c_DirectionStep);
                continue;
            }

            s_Bytes.AddRange(PackPart(p_Light.Parts[i]));
        }

        foreach (var s_Lamp in p_Lamps)
            s_Bytes.AddRange(PackPart(s_Lamp));

        AddBytes(s_Bytes, p_Light.OpenSky.AsVector3(), c_DirectionStep);
        s_Bytes.Add(ToByte(p_Light.OpenSky.W, c_DirectionStep));
        return [.. s_Bytes];
    }

    private static byte[] PackPart(ProbeLight p_Light)
    {
        var s_Colour = PackColour(p_Light.Constant);
        var s_Bytes = new List<byte>(BitConverter.GetBytes(s_Colour));
        AddBytes(s_Bytes, GridLight.GetBrightness(p_Light).AsVector3() / MathF.Max(Vector3.Dot(UnpackColour(s_Colour), GridLight.Luma), c_Smallest), c_DirectionStep);
        return [.. s_Bytes];
    }

    private static void AddBytes(List<byte> p_Bytes, Vector3 p_Values, float p_Step)
    {
        for (var i = 0; i < 3; ++i)
            p_Bytes.Add(ToByte(p_Values[i], p_Step));
    }

    private static byte ToByte(float p_Value, float p_Step) => (byte)(sbyte)Math.Clamp(MathF.Round(p_Value / p_Step), -127.0f, 127.0f);

    /// <summary>Nine bits for each colour and five for the exponent that they share, as in DXGI_FORMAT_R9G9B9E5_SHAREDEXP.</summary>
    private static uint PackColour(Vector3 p_Colour)
    {
        var s_Colour = Vector3.Clamp(p_Colour, Vector3.Zero, new Vector3(65408.0f));
        var s_Largest = MathF.Max(s_Colour.X, MathF.Max(s_Colour.Y, s_Colour.Z));
        var s_Exponent = Math.Clamp((int)MathF.Floor(MathF.Log2(MathF.Max(s_Largest, 1e-9f))) + 16, 0, 31);
        if (MathF.Round(s_Largest * MathF.ScaleB(1.0f, 24 - s_Exponent)) > 511.0f)
            ++s_Exponent;

        var s_Values = s_Colour * MathF.ScaleB(1.0f, 24 - s_Exponent);
        return (uint)MathF.Round(s_Values.X) | (uint)MathF.Round(s_Values.Y) << 9 | (uint)MathF.Round(s_Values.Z) << 18 | (uint)s_Exponent << 27;
    }

    private static Vector3 UnpackColour(uint p_Colour) =>
        new Vector3(p_Colour & 511, p_Colour >> 9 & 511, p_Colour >> 18 & 511) * MathF.ScaleB(1.0f, (int)(p_Colour >> 27) - 24);
}
