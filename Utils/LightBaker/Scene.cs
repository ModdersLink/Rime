using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <param name="Name">Ends in marks for how the game draws the material, see LightSceneExporter.cs.</param>
public readonly record struct Material(string Name, Vector3 Albedo)
{
    public bool IsDoubleSided { get; } = Name.Contains(" #doublesided");
    public bool CastsShadow { get; } = !Name.Contains(" #noshadow");

    /// <summary>The share of holes in a cut-out material.</summary>
    public float OpenShare { get; } = Name.Split(" #open=") is [_, var s_Rest] ? float.Parse(s_Rest.Split(' ')[0], CultureInfo.InvariantCulture) : 0.0f;

    /// <summary>If all light ends at the front and in the shadow map.</summary>
    public bool IsPlain => !IsDoubleSided && CastsShadow && OpenShare == 0.0f;
}

/// <summary>The shaders read this as Lamp of scene.glsl.</summary>
public readonly record struct Lamp(Vector3 Colour, Vector3 Position, Vector3 Forward, float Radius, float InnerAngle, float OuterAngle);

/// <summary>A mesh with the number of a material for each triangle, and a matrix for each place where it stands.</summary>
/// <param name="Type">EnlightenType: 0 dynamic, 1 light probe, 2 static.</param>
/// <param name="Vertices">In memory that does not move, as the other arrays.</param>
public sealed record Mesh(string Name, int Type, Vector3[] Vertices, int[] Indices, int[] Materials, Matrix4x4[] Placements);

/// <summary>A level as the baker needs it. Placements are numbered through all meshes in order.</summary>
public sealed class Scene
{
    // Marks of a lamp, see LightSceneExporter.cs
    private const byte c_IsLit = 1;
    private const byte c_IsBlinking = 4;
    private const byte c_CanBreak = 8;

    public List<Material> Materials { get; init; } = [];
    public List<Mesh> Meshes { get; init; } = [];
    public List<Lamp> Lamps { get; init; } = [];
    /// <summary>Those of the lamps that no sequence changes. The game follows them.</summary>
    public List<Lamp> SteadyLamps { get; init; } = [];
    /// <summary>Those that a sequence turns on and off all the time.</summary>
    public HashSet<Lamp> BlinkingLamps { get; init; } = [];

    /// <summary>Those of the steady lamps that go out when an object breaks.</summary>
    public List<(Lamp Lamp, Wall Holder)> BreakableLamps { get; init; } = [];

    /// <summary>The lowest and the highest x and z of the area that gets light: x, z, x, z.</summary>
    public Vector4 Borders { get; set; }

    /// <summary>Of the sky and half of the sun in the level. The game compares the present light with it.</summary>
    public float Brightness { get; private set; }

    /// <summary>The direction to the sun of the level, as its bounced light has it.</summary>
    public Vector3 ToSun { get; private set; }

    /// <summary>The placements that do not stand at the start of a round: damaged parts, ruins and what the level leaves out.</summary>
    public HashSet<int> Hidden { get; private set; } = [];

    /// <summary>What can break, single parts first and then whole buildings.</summary>
    public Wall[] Walls { get; private set; } = [];

    public static Scene Load(string p_Path)
    {
        var s_Scene = new Scene();
        using var s_In = new BinaryReader(new BufferedStream(File.OpenRead(p_Path), 1 << 20));

        var s_MaterialCount = s_In.ReadInt32();
        for (var i = 0; i < s_MaterialCount; ++i)
            s_Scene.Materials.Add(new Material(s_In.ReadString(), Read<Vector3>(s_In)));

        var s_MeshCount = s_In.ReadInt32();
        for (var i = 0; i < s_MeshCount; ++i)
            s_Scene.Meshes.Add(ReadMesh(s_In));

        var s_LampCount = s_In.ReadInt32();
        for (var i = 0; i < s_LampCount; ++i)
        {
            var s_Marks = s_In.ReadByte();
            var s_Lamp = Read<Lamp>(s_In);
            var s_Holder = (s_Marks & c_CanBreak) == 0 ? null : new Wall(s_Lamp.Position, [], []) { Mesh = s_In.ReadString(), Place = Read<Vector3>(s_In), Part = s_In.ReadInt32() };
            if ((s_Marks & c_IsLit) == 0 || s_Lamp.Radius <= 1.0f)
                continue;

            s_Scene.Lamps.Add(s_Lamp);
            if ((s_Marks & ~c_CanBreak) == c_IsLit)
            {
                s_Scene.SteadyLamps.Add(s_Lamp);
                if (s_Holder != null)
                    s_Scene.BreakableLamps.Add((s_Lamp, s_Holder));
            }

            if ((s_Marks & c_IsBlinking) != 0)
                s_Scene.BlinkingLamps.Add(s_Lamp);
        }

        s_Scene.Borders = Read<Vector4>(s_In);
        s_Scene.Brightness = s_In.ReadSingle();
        s_Scene.ToSun = Read<Vector3>(s_In);
        s_Scene.Hidden = [.. ReadNumbers(s_In)];
        s_Scene.Walls = new Wall[s_In.ReadInt32()];
        for (var i = 0; i < s_Scene.Walls.Length; ++i)
            s_Scene.Walls[i] = new Wall(Read<Vector3>(s_In), ReadNumbers(s_In), ReadNumbers(s_In)) { Mesh = s_In.ReadString(), Place = Read<Vector3>(s_In), Part = s_In.ReadInt32() };

        return s_Scene;
    }

    /// <summary>The level at the start of a round.</summary>
    public Scene WithoutHidden()
    {
        var s_Scene = new Scene
        {
            Materials = Materials,
            Lamps = [.. Lamps],
            SteadyLamps = [.. SteadyLamps],
            BlinkingLamps = BlinkingLamps,
            BreakableLamps = BreakableLamps,
            Borders = Borders,
            Brightness = Brightness,
            ToSun = ToSun,
        };
        var s_First = 0;
        foreach (var s_Mesh in Meshes)
        {
            Matrix4x4[] s_Shown = [.. s_Mesh.Placements.Where((_, i) => !Hidden.Contains(s_First + i))];
            if (s_Shown.Length > 0)
                s_Scene.Meshes.Add(s_Mesh with { Placements = s_Shown });

            s_First += s_Mesh.Placements.Length;
        }

        return s_Scene;
    }

    /// <summary>Adds the objects and the lamps of another scene.</summary>
    public void Add(Scene p_Other)
    {
        var s_FirstMaterial = Materials.Count;
        Materials.AddRange(p_Other.Materials);
        Meshes.AddRange(p_Other.Meshes.Select(p_Mesh => p_Mesh with { Materials = Array.ConvertAll(p_Mesh.Materials, p_Material => p_Material + s_FirstMaterial) }));
        Lamps.AddRange(p_Other.Lamps);
    }

    /// <summary>The boxes around the objects, each with all its parts, and around the reach of the lamps.</summary>
    public IEnumerable<(Vector3 Low, Vector3 High)> FindBoxes()
    {
        // The meshes of the parts of a model are MODEL#PART
        foreach (var s_Object in Meshes.SelectMany(p_Mesh => p_Mesh.Placements.Select(p_Placement => (Model: p_Mesh.Name.Split('#')[0], Placement: p_Placement, p_Mesh.Vertices)))
                     .GroupBy(p_Part => (p_Part.Model, p_Part.Placement)))
        {
            Vector3[] s_Vertices = [.. s_Object.SelectMany(p_Part => p_Part.Vertices).Select(p_Vertex => Vector3.Transform(p_Vertex, s_Object.Key.Placement))];
            yield return (s_Vertices.Aggregate(Vector3.Min), s_Vertices.Aggregate(Vector3.Max));
        }

        foreach (var s_Lamp in Lamps)
            yield return (s_Lamp.Position - new Vector3(s_Lamp.Radius), s_Lamp.Position + new Vector3(s_Lamp.Radius));
    }

    /// <summary>Name, type, middle of the box, origin and world box of each placement.</summary>
    public IEnumerable<string> DescribePlacements()
    {
        foreach (var s_Mesh in Meshes)
        {
            var s_Min = s_Mesh.Vertices.Aggregate(Vector3.Min);
            var s_Max = s_Mesh.Vertices.Aggregate(Vector3.Max);

            foreach (var s_Placement in s_Mesh.Placements)
            {
                var s_Corners = Enumerable.Range(0, 8).Select(i => Vector3.Transform(new Vector3(
                    (i & 1) == 0 ? s_Min.X : s_Max.X,
                    (i & 2) == 0 ? s_Min.Y : s_Max.Y,
                    (i & 4) == 0 ? s_Min.Z : s_Max.Z), s_Placement)).ToArray();

                Vector3[] s_Values =
                [
                    Vector3.Transform((s_Min + s_Max) / 2, s_Placement),
                    s_Placement.Translation,
                    s_Corners.Aggregate(Vector3.Min),
                    s_Corners.Aggregate(Vector3.Max),
                ];
                yield return $"{s_Mesh.Name}\t{s_Mesh.Type}\t" + string.Join('\t', s_Values.Select(v => FormattableString.Invariant($"{v.X}\t{v.Y}\t{v.Z}")));
            }
        }
    }

    private static Mesh ReadMesh(BinaryReader p_In)
    {
        var s_Name = p_In.ReadString();
        var s_Type = p_In.ReadInt32();
        var s_Vertices = ReadArray<Vector3>(p_In, p_In.ReadInt32());
        var s_TriangleCount = p_In.ReadInt32();
        var s_Indices = ReadArray<int>(p_In, s_TriangleCount * 3);
        var s_Materials = ReadArray<int>(p_In, s_TriangleCount);

        var s_Placements = new Matrix4x4[p_In.ReadInt32()];
        for (var i = 0; i < s_Placements.Length; ++i)
        {
            var s_Rows = ReadArray<Vector3>(p_In, 4);
            s_Placements[i] = new Matrix4x4(
                s_Rows[0].X, s_Rows[0].Y, s_Rows[0].Z, 0,
                s_Rows[1].X, s_Rows[1].Y, s_Rows[1].Z, 0,
                s_Rows[2].X, s_Rows[2].Y, s_Rows[2].Z, 0,
                s_Rows[3].X, s_Rows[3].Y, s_Rows[3].Z, 1);
        }

        return new Mesh(s_Name, s_Type, s_Vertices, s_Indices, s_Materials, s_Placements);
    }

    private static int[] ReadNumbers(BinaryReader p_In) => ReadArray<int>(p_In, p_In.ReadInt32());

    private static T Read<T>(BinaryReader p_In) where T : unmanaged => ReadArray<T>(p_In, 1)[0];

    private static T[] ReadArray<T>(BinaryReader p_In, int p_Count) where T : unmanaged
    {
        var s_Values = GC.AllocateUninitializedArray<T>(p_Count, true);
        p_In.BaseStream.ReadExactly(MemoryMarshal.AsBytes(s_Values.AsSpan()));
        return s_Values;
    }
}
