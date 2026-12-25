using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using LightBaker;

// LightBaker SCENE OUT [mode=grid] [rays=2048] [bounces=6] [threads=8] [device=TEXT] [raytracing=true]
// SCENE is the file LEVEL.scene of the command export_light_scene. OUT is a folder. It gets the light grid of the level for the game:
// the table lightgrid.bin, and in the folder chunks its tiles, each with the bytes of its id as name. For each LEVEL-MODE.scene beside SCENE
// it gets lightgrid-MODE.bin too. Tiles that the objects of the game mode do not change are the same as in the level.
// required=true: the player cannot turn the grid off.
// device=cpu uses the processor, device=TEXT the graphics card with TEXT in its name. Without it the first card with ray tracing or own memory is used, or the processor.
// raytracing=false: no card uses its ray tracing. All work as cards without it, which is slower.
// The light of walls that break needs a graphics card.
//
// The other modes make a file OUT with floats, to look at a scene. points= is a file of three floats each.
// mode=probes: for each point the numbers of ProbeParts in order.
// mode=surface: points= holds pairs of position and normal, OUT gets for each red, green, blue of the sky's 4 inputs, the sun steps and the lamps.
// mode=trace: points= holds pairs of origin and direction, OUT gets position, normal, placement and distance of each hit, and OUT.txt the placements.
// mode=compare: bakes some probes on the processor and on the card and says how much they differ, OUT stays empty. Both follow the same
// paths, so a large difference means that EmbreeBaker.cs and the shaders do not agree.

// Standard error gets only the reason of a failure
AppDomain.CurrentDomain.UnhandledException += (_, p_Event) =>
{
    var s_Error = (Exception)p_Event.ExceptionObject;
    Console.WriteLine(s_Error);
    Console.Error.WriteLine((s_Error is AggregateException s_Errors ? s_Errors.Flatten().InnerExceptions[0] : s_Error).Message);
    Environment.Exit(1);
};

var s_Options = args.Skip(2).Select(p_Argument => p_Argument.Split('=', 2)).ToDictionary(p_Pair => p_Pair[0], p_Pair => p_Pair[1]);
string[] s_Known = ["mode", "rays", "bounces", "threads", "device", "raytracing", "required", "points"];
if (s_Options.Keys.Except(s_Known).FirstOrDefault() is { } s_Unknown)
    throw new ArgumentException($"Unknown option {s_Unknown}");

string Option(string p_Name, string p_Default) => s_Options.GetValueOrDefault(p_Name, p_Default);

var (s_File, s_Out) = (args[0], args[1]);
var s_Mode = Option("mode", "grid");
var s_Threads = int.Parse(Option("threads", "8"));
var s_Settings = new BakeSettings(int.Parse(Option("rays", "2048")), int.Parse(Option("bounces", "6")));

var s_Clock = Stopwatch.StartNew();
var s_Full = Scene.Load(s_File);
var s_Scene = s_Full.WithoutHidden();
var s_SunSteps = Daylight.GetSunSteps(s_Scene.ToSun);

using var s_Gpu = FindGpu(Option("device", ""));

ILightBaker CreateBaker(Scene p_Scene, BakeSettings p_Settings, Vector3[] p_SunSteps) => s_Gpu == null ? new EmbreeBaker(p_Scene, p_SunSteps, p_Settings, s_Threads) : new GpuBaker(s_Gpu, p_Scene, p_SunSteps, p_Settings);
Console.WriteLine($"scene: {s_Clock.Elapsed.TotalSeconds:F2} s, {s_Scene.Meshes.Sum(p_Mesh => p_Mesh.Placements.Length)} placements, " +
                  $"{s_Scene.Lamps.Count} lamps, on {s_Gpu?.Name ?? "the processor"}");

s_Clock.Restart();
if (s_Mode == "grid")
{
    var s_LevelBaker = new LevelBaker(s_Scene, (p_Scene, p_Rays, p_HasSun) => CreateBaker(p_Scene, s_Settings with { Rays = p_Rays }, p_HasSun ? s_SunSteps : []), s_Settings.Rays, s_Threads);
    var (s_Grids, s_AirLight, s_LampParts) = s_LevelBaker.Bake();
    var s_Changes = BakeChanges(s_LevelBaker, s_Grids, s_LampParts);
    var s_Checksum = BitConverter.ToUInt32(SHA1.HashData(File.ReadAllBytes(s_File)));
    var s_Table = new GridFile(s_Out, s_Scene, s_Checksum, s_AirLight, s_LampParts, s_Changes.IsEmpty ? null : s_Changes, bool.Parse(Option("required", "false")));
    s_Table.Write("lightgrid", s_Grids);
    Console.WriteLine($"grid: {s_Clock.Elapsed.TotalSeconds:F2} s, {Process.GetCurrentProcess().PeakWorkingSet64 >> 20} MB at most" +
                      (s_Gpu == null ? "" : $", {s_Gpu.MostAllocated >> 20} MB on the card, longest step {s_Gpu.LongestSubmit.TotalMilliseconds:F0} ms"));

    var s_Level = Path.GetFileNameWithoutExtension(s_File);
    foreach (var s_ModeFile in Directory.GetFiles(Path.GetDirectoryName(Path.GetFullPath(s_File))!, $"{s_Level}-*.scene").Order(StringComparer.Ordinal))
    {
        s_Clock.Restart();
        var s_GameMode = Path.GetFileNameWithoutExtension(s_ModeFile)[(s_Level.Length + 1)..].ToLowerInvariant();
        s_Table.Write($"lightgrid-{s_GameMode}", s_LevelBaker.BakeGameMode(Scene.Load(s_ModeFile).WithoutHidden(), s_Grids));
        Console.WriteLine($"{s_GameMode}: {s_Clock.Elapsed.TotalSeconds:F2} s");
    }

    s_Table.DeleteOldFiles();
    return;
}

if (s_Mode == "compare")
{
    if (s_Gpu == null)
        throw new ArgumentException("mode=compare needs a graphics card");

    using var s_Rays = new EmbreeScene(s_Scene, s_Threads);
    var s_Grid = new Placer(s_Scene, s_Rays, s_Threads).Place(4.0f, false);
    Vector3[] s_Probes = [.. s_Grid.Probes.Keys.Order().Where((_, i) => i % 16 == 0).Select(s_Grid.GetPosition)];

    float[][] BakeOn(ILightBaker p_Baker)
    {
        using (p_Baker)
            return [.. p_Baker.Bake(s_Probes, false).SelectMany(p_Batch => p_Batch.Select(p_Parts => new GridLight(p_Parts).SampleBrightness().ToArray()))];
    }

    const float c_SmallestLight = 0.001f;
    float[] s_Stops = [.. BakeOn(new EmbreeBaker(s_Scene, s_SunSteps, s_Settings, s_Threads)).Zip(BakeOn(new GpuBaker(s_Gpu, s_Scene, s_SunSteps, s_Settings)), (p_First, p_Second) =>
        p_First.Zip(p_Second).Max(p_Side => MathF.Abs(MathF.Log2((p_Side.Second + c_SmallestLight) / (p_Side.First + c_SmallestLight))))).Order()];
    Console.WriteLine($"{s_Stops.Length} probes: half of them differ by less than {s_Stops[s_Stops.Length / 2]:F4} stops, 99 % by less than {s_Stops[s_Stops.Length * 99 / 100]:F4}, the largest by {s_Stops[^1]:F4}");
    return;
}

var s_Points = MemoryMarshal.Cast<byte, Vector3>(File.ReadAllBytes(s_Options["points"])).ToArray();
using (var s_Baker = CreateBaker(s_Scene, s_Settings, s_SunSteps))
using (var s_Data = new BufferedStream(File.Create(s_Out), 1 << 20))
{
    if (s_Mode == "trace")
    {
        s_Data.Write(MemoryMarshal.AsBytes(s_Baker.Trace(s_Points).AsSpan()));
        File.WriteAllLines(s_Out + ".txt", s_Scene.DescribePlacements());
    }
    else
    {
        var s_Light = new Vector3[GridLight.PartCount];
        foreach (var s_Parts in s_Baker.Bake(s_Points, s_Mode == "surface").SelectMany(p_Batch => p_Batch))
        {
            if (s_Mode == "surface")
            {
                s_Parts.GetSurfaceLight(s_Light);
                s_Data.Write(MemoryMarshal.AsBytes(s_Light.AsSpan()));
            }
            else
            {
                s_Data.Write(MemoryMarshal.AsBytes(s_Parts.Numbers));
            }
        }
    }
}

Console.WriteLine($"{s_Mode}: {s_Clock.Elapsed.TotalSeconds:F2} s for {s_Points.Length / (s_Mode == "probes" ? 1 : 2)} points, {s_Settings}, " +
                  $"{Process.GetCurrentProcess().PeakWorkingSet64 >> 20} MB at most" +
                  (s_Gpu == null ? "" : $", {s_Gpu.MostAllocated >> 20} MB on the card, longest step {s_Gpu.LongestSubmit.TotalMilliseconds:F0} ms"));

Gpu? FindGpu(string p_Name)
{
    if (p_Name == "cpu")
        return null;

    var s_Found = Gpu.Find(p_Name, bool.Parse(Option("raytracing", "true")), out var s_Reason);
    if (s_Found == null && p_Name.Length > 0)
        throw new ArgumentException(s_Reason);

    if (s_Found == null)
        Console.WriteLine($"{s_Reason} The processor does the work, which takes many times longer.");

    return s_Found;
}

WallFile BakeChanges(LevelBaker p_LevelBaker, ProbeGrid[] p_Grids, LampPart[] p_LampParts)
{
    if (s_Gpu == null || s_Full.Walls.Length == 0)
    {
        if (s_Full.Walls.Length > 0)
            Console.WriteLine($"The light of {s_Full.Walls.Length} walls that break is left out, it needs a graphics card.");

        var s_Lamps = new WallFile([]);
        p_LevelBaker.BakeBreakableLamps(p_Grids, p_LampParts, s_Lamps);
        return s_Lamps;
    }

    s_Full.Lamps.RemoveAll(p_Lamp => p_LampParts.Any(p_Part => p_Part.Lamps.Contains(p_Lamp)));
    using var s_Baker = new GpuBaker(s_Gpu, s_Full, s_SunSteps, s_Settings);
    var s_WallBaker = new WallBaker(p_Grids, s_Baker, s_Full, s_Threads);
    var s_File = s_WallBaker.Bake();
    s_WallBaker.BakeLamps(s_File, p_LevelBaker.BakeBreakableLamps(p_Grids, p_LampParts, s_File));
    return s_File;
}
