using System.Buffers.Binary;
using System.Text;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <param name="Id">A new identifier, from which those of the pictures come.</param>
/// <param name="Name">The folder of the pictures' names.</param>
/// <param name="Size">The side of the square of the level in metres.</param>
/// <param name="Ground">
/// A file with what a ray from above meets in each cell of the square, in rows from north to south, each from west to
/// east. A cell is a <see cref="GroundCell"/> and its height in tenths of a metre as an Int16.
/// </param>
/// <param name="Photos">Files with PNG pictures in base 64 of the square from above in rows from north to south, each from west to east.</param>
/// <param name="Picture">A PNG or DDS file of the author with north at the top, in place of Photos.</param>
public sealed record MinimapRequest(Guid Id, string Name, float Size, string Ground, string[]? Photos, string? Picture);

/// <param name="Photo">The TextureAsset for UIMinimapData.DetailTexture.</param>
/// <param name="Houses">The UIDistanceFieldAsset for UIMinimapData.Detail.</param>
/// <param name="Roads">The UIDistanceFieldAsset with the roads and the water, for UIMinimapData.Vegetation.</param>
public sealed record MinimapAssets(AssetReference Photo, AssetReference Houses, AssetReference Roads);

/// <param name="Photo">As in <see cref="MinimapAssets"/>, and so are Houses and Roads.</param>
/// <param name="Preview">The photo with the houses, roads and water as a small PNG in base 64, with north at the top.</param>
public sealed record MinimapReport(string[] Files, AssetReference Photo, AssetReference Houses, AssetReference Roads, string Preview);

public enum GroundCell : byte
{
    None,
    Ground,
    Road,
    Water,
    Object,
}

/// <summary>Makes the three pictures of a level's minimap as the game has them, in the bundle of a superbundle of its own.</summary>
public static class MinimapPictures
{
    const int c_CellBytes = 3;
    const int c_PhotoSize = 2048;
    const int c_RoadsSize = 512;
    const int c_PreviewSize = 512;

    // The mean and the spread of the photos in the maps of the game.
    const double c_Mean = 88;
    const double c_Spread = 48;
    // Bare ground would else become noise.
    const double c_MaxContrast = 3;

    // An object is a house or a wall from this height above the ground in tenths of a metre and this area on. Smaller pieces of a road or
    // of water are left out.
    const int c_HouseHeight = 6;
    const float c_HouseArea = 10;
    const float c_RoadArea = 150;

    // How much a texel is brighter than its neighbour towards the middle of a shape, and the brightest value.
    const double c_HouseSlope = 2.5;
    const double c_RoadSlope = 8;
    const double c_Edge = 128;
    const double c_Top = 160;

    /// <summary>Writes the superbundle under the output folder.</summary>
    public static MinimapReport Build(IEngineMounter p_Mounter, string p_Superbundle, MinimapRequest p_Request, string? p_Folder, string p_Output)
    {
        if (p_Request.Size is not > 0)
            throw new BuildException(BuildError.InvalidInput, "A minimap needs a size above 0.", Field: "size");

        byte[] Read(string? p_File, string p_Field) => File.ReadAllBytes(StoredFile.Find(p_Folder, p_File, p_Field, "The request has no " + p_Field + ".",
            "A file of the minimap is missing on the server. Make the minimap again."));

        var s_Photo = p_Request.Picture != null
            ? Grey(Read(p_Request.Picture, "picture"), c_PhotoSize)
            : Level(Together((p_Request.Photos ?? []).Select(p_File => Convert.FromBase64String(Encoding.ASCII.GetString(Read(p_File, "photo")))).ToList()));
        var (s_HouseCells, s_RoadCells, s_Cells) = Shapes(Read(p_Request.Ground, "ground"), p_Request);
        var s_Houses = Distances(s_HouseCells, s_Cells, s_Cells, c_HouseSlope);
        var s_Roads = Distances(s_RoadCells, s_Cells, c_RoadsSize, c_RoadSlope);

        var s_Bundle = BundleBuilder.Create(p_Superbundle);
        var s_Pictures = Add(s_Bundle, p_Mounter.GetEngineType(), p_Request.Id, p_Request.Name, s_Photo, s_Houses, s_Roads);
        SuperbundleOutput.Write(SuperbundleBuilder.Create(p_Mounter.GetEngineType(), p_Superbundle).WithBundle(s_Bundle.Build()), p_Output, p_Superbundle, p_Mounter);

        return new MinimapReport([$"{p_Superbundle}.toc", $"{p_Superbundle}.sb"], s_Pictures.Photo, s_Pictures.Houses, s_Pictures.Roads,
            Convert.ToBase64String(Png.Encode(Preview(s_Photo, s_Houses, s_Roads), c_PreviewSize, c_PreviewSize, 1)));
    }

    /// <summary>The photo with the shapes on it, about as bright as the game shows them.</summary>
    static byte[] Preview(params byte[][] p_Pictures)
    {
        var s_Small = p_Pictures.Select(p_Picture =>
        {
            var s_Size = (int)System.Math.Sqrt(p_Picture.Length);
            return Resize(p_Picture, s_Size, s_Size, c_PreviewSize);
        }).ToList();

        return s_Small[0].Select((p_Photo, i) => (byte)System.Math.Min(p_Photo * 0.8 + (s_Small[1][i] >= c_Edge ? 75 : 0) + (s_Small[2][i] >= c_Edge ? 25 : 0), 255)).ToArray();
    }

    /// <summary>Black pictures for a level that has no minimap yet. A minimap can take their place while the level runs.</summary>
    public static MinimapAssets AddEmpty(BundleBuilder p_Bundle, EngineType p_Engine, Guid p_Id, string p_Name) =>
        Add(p_Bundle, p_Engine, p_Id, p_Name, new byte[16], new byte[16], new byte[16]);

    /// <summary>Puts the square pictures with north at the top into a bundle.</summary>
    static MinimapAssets Add(BundleBuilder p_Bundle, EngineType p_Engine, Guid p_Id, string p_Name, byte[] p_Photo, byte[] p_Houses, byte[] p_Roads)
    {
        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(p_Engine);

        TextureData Texture(string p_Key, byte[] p_Texels)
        {
            var s_Size = (int)System.Math.Sqrt(p_Texels.Length);
            // The game shows the first texel in the south-east.
            var s_Texture = s_Partitions.GreyTexture(AssetIds.For(p_Id.ToString(), p_Key), $"{p_Name}/{p_Key}", s_Size, s_Size, p_Texels.Reverse().ToArray());
            p_Bundle.WithPartition(s_Texture.Partition).WithResource(s_Texture.Resource).WithChunk(s_Texture.Chunk);
            return s_Texture;
        }

        AssetReference DistanceField(string p_Key, byte[] p_Texels)
        {
            var (s_Field, s_Reference) = s_Partitions.DistanceField(AssetIds.For(p_Id.ToString(), p_Key + "/field"), $"{p_Name}/{p_Key}_field", Texture(p_Key, p_Texels));
            p_Bundle.WithPartition(s_Field);
            return s_Reference;
        }

        var s_Summary = Texture("photo", p_Photo).Summary;

        return new MinimapAssets(new AssetReference(s_Summary.Name, s_Summary.Partition, s_Summary.Instance), DistanceField("houses", p_Houses), DistanceField("roads", p_Roads));
    }

    /// <summary>The square of all photos, which have the same size.</summary>
    static byte[] Together(List<byte[]> p_Photos)
    {
        var s_Side = (int)System.Math.Sqrt(p_Photos.Count);
        if (s_Side == 0 || s_Side * s_Side != p_Photos.Count || c_PhotoSize % s_Side != 0)
            throw new BuildException(BuildError.InvalidInput, "The minimap needs 1, 4, 16 or 64 photos.", Field: "photos");

        var s_Size = c_PhotoSize / s_Side;
        var s_Texels = new byte[c_PhotoSize * c_PhotoSize];
        Parallel.For(0, p_Photos.Count, i =>
        {
            var s_Photo = Grey(p_Photos[i], s_Size);
            for (var y = 0; y < s_Size; ++y)
                s_Photo.AsSpan(y * s_Size, s_Size).CopyTo(s_Texels.AsSpan((i / s_Side * s_Size + y) * c_PhotoSize + i % s_Side * s_Size));
        });

        return s_Texels;
    }

    /// <summary>The brightness of a picture as a square.</summary>
    static byte[] Grey(byte[] p_File, int p_Size)
    {
        TextureImage s_Image;
        try
        {
            s_Image = ImageImport.Decode(p_File);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "picture");
        }

        var s_Grey = new byte[s_Image.Width * s_Image.Height];
        for (var i = 0; i < s_Grey.Length; ++i)
            s_Grey[i] = (byte)System.Math.Round(0.299 * s_Image.Data[i * 4] + 0.587 * s_Image.Data[i * 4 + 1] + 0.114 * s_Image.Data[i * 4 + 2]);

        return Resize(s_Grey, s_Image.Width, s_Image.Height, p_Size);
    }

    /// <summary>Each texel is the mean of those that it covers, or the nearest one when it covers none.</summary>
    static byte[] Resize(byte[] p_Texels, int p_Width, int p_Height, int p_Size)
    {
        if (p_Width == p_Size && p_Height == p_Size)
            return p_Texels;

        var s_Result = new byte[p_Size * p_Size];
        Parallel.For(0, p_Size, y =>
        {
            int s_Top = (int)((long)y * p_Height / p_Size), s_Bottom = System.Math.Max(s_Top + 1, (int)((y + 1L) * p_Height / p_Size));
            for (var x = 0; x < p_Size; ++x)
            {
                int s_Left = (int)((long)x * p_Width / p_Size), s_Right = System.Math.Max(s_Left + 1, (int)((x + 1L) * p_Width / p_Size));
                var s_Sum = 0;
                for (var v = s_Top; v < s_Bottom; ++v)
                for (var u = s_Left; u < s_Right; ++u)
                    s_Sum += p_Texels[v * p_Width + u];
                s_Result[y * p_Size + x] = (byte)(s_Sum / ((s_Bottom - s_Top) * (s_Right - s_Left)));
            }
        });

        return s_Result;
    }

    /// <summary>Gives the photo the brightness and contrast of those in the game.</summary>
    static byte[] Level(byte[] p_Texels)
    {
        var s_Mean = p_Texels.Average(p_T => (double)p_T);
        var s_Spread = System.Math.Sqrt(p_Texels.Average(p_T => (p_T - s_Mean) * (p_T - s_Mean)));
        var s_Scale = System.Math.Min(c_Spread / s_Spread, c_MaxContrast);

        return p_Texels.Select(p_T => (byte)System.Math.Clamp(c_Mean + (p_T - s_Mean) * s_Scale, 0, 255)).ToArray();
    }

    static (bool[] Houses, bool[] Roads, int Size) Shapes(byte[] p_Ground, MinimapRequest p_Request)
    {
        var s_Size = (int)System.Math.Sqrt(p_Ground.Length / c_CellBytes);
        if (s_Size == 0 || s_Size * s_Size * c_CellBytes != p_Ground.Length)
            throw new BuildException(BuildError.InvalidInput, "The ground of the minimap is not a square.", Field: "ground");

        var s_Heights = new short[s_Size * s_Size];
        for (var i = 0; i < s_Heights.Length; ++i)
            s_Heights[i] = BinaryPrimitives.ReadInt16LittleEndian(p_Ground.AsSpan(i * c_CellBytes + 1));

        GroundCell Cell(int p_Index) => (GroundCell)p_Ground[p_Index * c_CellBytes];
        var s_Ground = NearestHeights(s_Heights, s_Size, i => Cell(i) is GroundCell.Ground or GroundCell.Road or GroundCell.Water);
        var s_Houses = new bool[s_Heights.Length];
        var s_Roads = new bool[s_Heights.Length];

        for (var i = 0; i < s_Heights.Length; ++i)
        {
            s_Houses[i] = Cell(i) == GroundCell.Object && s_Heights[i] - s_Ground[i] >= c_HouseHeight;
            s_Roads[i] = Cell(i) is GroundCell.Road or GroundCell.Water;
        }

        var s_CellArea = p_Request.Size / s_Size * (p_Request.Size / s_Size);
        DropSmall(s_Houses, s_Size, c_HouseArea / s_CellArea);
        DropSmall(s_Roads, s_Size, c_RoadArea / s_CellArea);

        return (s_Houses, Smooth(s_Roads, s_Size), s_Size);
    }

    /// <summary>For each cell the height of the nearest one that is known.</summary>
    static short[] NearestHeights(short[] p_Heights, int p_Size, Func<int, bool> p_IsKnown)
    {
        var s_Heights = (short[])p_Heights.Clone();
        var s_IsKnown = Enumerable.Range(0, p_Heights.Length).Select(p_IsKnown).ToArray();
        var s_Queue = new Queue<int>(Enumerable.Range(0, p_Heights.Length).Where(i => s_IsKnown[i]));

        while (s_Queue.TryDequeue(out var s_Cell))
        {
            foreach (var s_Next in Neighbours(s_Cell, p_Size))
            {
                if (s_IsKnown[s_Next])
                    continue;

                s_IsKnown[s_Next] = true;
                s_Heights[s_Next] = s_Heights[s_Cell];
                s_Queue.Enqueue(s_Next);
            }
        }

        return s_Heights;
    }

    static void DropSmall(bool[] p_Shape, int p_Size, float p_Cells)
    {
        var s_IsSeen = new bool[p_Shape.Length];
        for (var i = 0; i < p_Shape.Length; ++i)
        {
            if (!p_Shape[i] || s_IsSeen[i])
                continue;

            var s_Piece = new List<int> { i };
            s_IsSeen[i] = true;
            for (var j = 0; j < s_Piece.Count; ++j)
            {
                foreach (var s_Next in Neighbours(s_Piece[j], p_Size).Where(p_N => p_Shape[p_N] && !s_IsSeen[p_N]))
                {
                    s_IsSeen[s_Next] = true;
                    s_Piece.Add(s_Next);
                }
            }

            if (s_Piece.Count < p_Cells)
                s_Piece.ForEach(p_Cell => p_Shape[p_Cell] = false);
        }
    }

    /// <summary>
    /// Straightens the edges, which follow the coarse materials of the ground. What is too narrow for it stays as it is.
    /// </summary>
    static bool[] Smooth(bool[] p_Shape, int p_Size)
    {
        const int c_Reach = 3;

        bool[] AtLeast(bool[] p_Cells, int p_Reach, double p_Share)
        {
            var s_Result = new bool[p_Cells.Length];
            Parallel.For(0, p_Size, y =>
            {
                for (var x = 0; x < p_Size; ++x)
                {
                    int s_Count = 0, s_All = 0;
                    for (var v = System.Math.Max(y - p_Reach, 0); v <= System.Math.Min(y + p_Reach, p_Size - 1); ++v)
                    for (var u = System.Math.Max(x - p_Reach, 0); u <= System.Math.Min(x + p_Reach, p_Size - 1); ++u)
                    {
                        ++s_All;
                        if (p_Cells[v * p_Size + u])
                            ++s_Count;
                    }
                    s_Result[y * p_Size + x] = s_Count > 0 && s_Count >= s_All * p_Share;
                }
            });

            return s_Result;
        }

        var s_Wide = AtLeast(p_Shape, c_Reach, 0.5);
        var s_NearWide = AtLeast(s_Wide, c_Reach, 0);

        return p_Shape.Select((p_IsSet, i) => s_Wide[i] || p_IsSet && !s_NearWide[i]).ToArray();
    }

    /// <summary>The cells around a cell, with those at its corners.</summary>
    static IEnumerable<int> Neighbours(int p_Cell, int p_Size)
    {
        int s_Row = p_Cell / p_Size, s_Column = p_Cell % p_Size;
        for (var y = System.Math.Max(s_Row - 1, 0); y <= System.Math.Min(s_Row + 1, p_Size - 1); ++y)
        for (var x = System.Math.Max(s_Column - 1, 0); x <= System.Math.Min(s_Column + 1, p_Size - 1); ++x)
        {
            if (x != s_Column || y != s_Row)
                yield return y * p_Size + x;
        }
    }

    /// <summary>A picture whose brightness tells how far a texel is from the edge of the shape: c_Edge on it, brighter inside.</summary>
    static byte[] Distances(bool[] p_Shape, int p_Cells, int p_Size, double p_Slope)
    {
        var s_Outside = SquaredDistances(p_Shape, p_Cells, true);
        var s_Inside = SquaredDistances(p_Shape, p_Cells, false);
        // A cell is half a cell from the edge that it has with its neighbour.
        var s_Distances = s_Outside.Zip(s_Inside, (p_Out, p_In) => p_In > 0 ? System.Math.Sqrt(p_In) - 0.5 : 0.5 - System.Math.Sqrt(p_Out)).ToArray();
        var s_PerCell = p_Slope * p_Size / p_Cells;
        var s_Texels = Straight(s_Distances, p_Cells).Select(p_Distance => (byte)System.Math.Clamp(c_Edge + s_PerCell * p_Distance, 0, c_Top)).ToArray();

        return Resize(s_Texels, p_Cells, p_Cells, p_Size);
    }

    /// <summary>
    /// The means of the cells around each cell, which make a slanted edge straight that has a step at each cell. Walls and alleys that are as narrow as
    /// a cell have the other sign there and stay as they are.
    /// </summary>
    static double[] Straight(double[] p_Distances, int p_Size)
    {
        const int c_Reach = 2;

        var s_Result = new double[p_Distances.Length];
        Parallel.For(0, p_Size, y =>
        {
            for (var x = 0; x < p_Size; ++x)
            {
                double s_Sum = 0;
                var s_Count = 0;
                for (var v = System.Math.Max(y - c_Reach, 0); v <= System.Math.Min(y + c_Reach, p_Size - 1); ++v)
                for (var u = System.Math.Max(x - c_Reach, 0); u <= System.Math.Min(x + c_Reach, p_Size - 1); ++u)
                {
                    s_Sum += p_Distances[v * p_Size + u];
                    ++s_Count;
                }

                var s_Distance = p_Distances[y * p_Size + x];
                s_Result[y * p_Size + x] = s_Sum > 0 == s_Distance > 0 ? s_Sum / s_Count : s_Distance;
            }
        });

        return s_Result;
    }

    /// <summary>For each cell the square of the distance to the nearest cell with this value.</summary>
    static double[] SquaredDistances(bool[] p_Shape, int p_Size, bool p_Value)
    {
        // More than any distance, but small enough for the exact sums below.
        var s_Far = 4.0 * p_Size * p_Size;
        var s_Distances = p_Shape.Select(p_S => p_S == p_Value ? 0 : s_Far).ToArray();

        Parallel.For(0, p_Size, x => Pass(s_Distances, x, p_Size, p_Size));
        Parallel.For(0, p_Size, y => Pass(s_Distances, y * p_Size, 1, p_Size));

        return s_Distances;
    }

    /// <summary>One line of the distance transform of Felzenszwalb and Huttenlocher: the lowest of the parabolas over all cells.</summary>
    static void Pass(double[] p_Distances, int p_Start, int p_Step, int p_Count)
    {
        var s_Line = new double[p_Count];
        for (var i = 0; i < p_Count; ++i)
            s_Line[i] = p_Distances[p_Start + i * p_Step];

        var s_Places = new int[p_Count];
        var s_Starts = new double[p_Count];
        var s_Last = 0;
        s_Starts[0] = double.NegativeInfinity;

        double Crossing(int p_A, int p_B) => (s_Line[p_B] + (double)p_B * p_B - s_Line[p_A] - (double)p_A * p_A) / (2.0 * (p_B - p_A));

        for (var i = 1; i < p_Count; ++i)
        {
            while (s_Last > 0 && Crossing(s_Places[s_Last], i) <= s_Starts[s_Last])
                --s_Last;

            s_Starts[s_Last + 1] = Crossing(s_Places[s_Last], i);
            s_Places[++s_Last] = i;
        }

        for (int i = 0, s_Place = 0; i < p_Count; ++i)
        {
            while (s_Place < s_Last && s_Starts[s_Place + 1] < i)
                ++s_Place;

            var s_Offset = (double)i - s_Places[s_Place];
            p_Distances[p_Start + i * p_Step] = s_Line[s_Places[s_Place]] + s_Offset * s_Offset;
        }
    }
}
