using System.Globalization;
using System.Numerics;
using RimeLib.Math;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>
/// Reads the game mode of a level: conquest, rush, squad rush or squad deathmatch. Each level has one. All are made of capture
/// points, which hold the spawns of a team, and of events that turn them on and off.
/// </summary>
public sealed class ModeReader
{
    private const string c_Neutral = "TeamNeutral";

    /// <summary>In the names of the vehicles that only the scene at the end of a round shows.</summary>
    private const string c_Victory = "Victory";

    /// <summary>The folder of the weapons that stand on the ground.</summary>
    private const string c_Emplacements = "/stationary/";

    /// <summary>The teams of a squad deathmatch take turns in as many parts of the map.</summary>
    private const int c_Zones = 4;

    private readonly GameContent m_Content;
    private readonly IReadOnlyCollection<DbxInstance> m_Objects;
    private readonly List<DbxInstance> m_Points;
    private readonly ILookup<string, Event> m_Out, m_In;

    /// <summary>The points that a spawner belongs to. Its vehicles come when a team holds the point.</summary>
    private readonly ILookup<string, DbxInstance> m_Owners;

    internal readonly record struct Event(string From, string Name, string To, string Does);

    /// <summary>What a base of a rush is made of, by the event that ends it.</summary>
    private sealed record Stage(List<DbxInstance> Crates, DbxInstance Attackers, DbxInstance Defenders);

    public ModeReader(GameContent p_Content, DbxInstance p_Level)
    {
        (m_Content, m_Objects) = (p_Content, p_Level.Partition.Instances);
        m_Points = m_Objects.Where(p_I => p_I.Type == "CapturePointEntityData").ToList();
        m_Owners = m_Points.SelectMany(p_P => p_P.References("Spawners").Select(p_Spawner => (Point: p_P, Spawner: p_Spawner))).ToLookup(p_O => p_O.Spawner, p_O => p_O.Point, StringComparer.OrdinalIgnoreCase);
        var s_Events = p_Level.Items("EventConnections").Select(DbxInstance.Named).Select(p_Event =>
        {
            string Id(string p_Field) => p_Event.GetValueOrDefault(p_Field)?.Reference ?? "";
            string Name(string p_Field) => p_Event.GetValueOrDefault(p_Field) is { } s_Node ? DbxInstance.Named(s_Node).GetValueOrDefault("Name")?.Text ?? "" : "";
            return new Event(Id("Source"), Name("SourceEvent"), Id("Target"), Name("TargetEvent"));
        }).ToList();
        m_Out = s_Events.ToLookup(p_E => p_E.From, StringComparer.OrdinalIgnoreCase);
        m_In = s_Events.ToLookup(p_E => p_E.To, StringComparer.OrdinalIgnoreCase);

        var s_Stages = Stages();
        Crates = s_Stages.SelectMany(p_S => p_S.Crates).Select(p_C => p_C.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (s_Stages.Count > 0)
            (Mode, Setup, Vehicles) = Rush(s_Stages);
        else if (m_Points.Any(p_P => p_P.Text("InitialOwnerTeam") == "Team4"))
            (Mode, Setup, Vehicles) = ("SquadDeathMatch0", Deathmatch(), Placed(IsOn).ToList());
        else
            (Mode, Setup, Vehicles) = ("ConquestSmall0", Conquest(), Placed(p_Spawn => IsOn(p_Spawn) || m_Owners.Contains(p_Spawn.Id)).ToList());

        Setup.DeathAreas = DeathAreas().ToArray();
    }

    /// <summary>The name of the mode in the map list of the later games.</summary>
    public string Mode { get; }

    public LevelModeSetup Setup { get; }
    public IReadOnlyList<ImportedVehicle> Vehicles { get; }

    /// <summary>The vehicles of a rush that come with a later base.</summary>
    public int LaterVehicles { get; private set; }

    /// <summary>The crates of a rush. The station that a later game puts at the place of one is as big and would be in it.</summary>
    public IReadOnlySet<string> Crates { get; }

    private LevelModeSetup Conquest()
    {
        LevelModeBase Base(string p_Team) => m_Points.Where(p_P => p_P.Bool("UnableToChangeTeam") && p_P.Text("InitialOwnerTeam") == p_Team).Select(Point).Select(Lower).FirstOrDefault() ??
                                            throw new BuildException(BuildError.Unsupported, $"The level has no base of {p_Team}.");

        // On some levels each team has an area of its own, which has its base and not that of the other.
        double[][][] Area(string p_Team) => Areas().Where(p_A => p_A.Text("Team") == p_Team).Take(1).SelectMany(Rings).ToArray();
        var (s_Base1, s_Base2) = (Base("Team1"), Base("Team2"));
        (s_Base1.Areas, s_Base2.Areas) = (Area("Team1"), Area("Team2"));
        var s_Shared = Areas().Where(p_A => p_A.Text("Team") is not ("Team1" or "Team2")).Take(1).SelectMany(Rings);

        var s_Tickets = m_Objects.Where(p_I => p_I.Type == "TicketCounterEntityData").Select(p_I => p_I.Integer("InitialTicketCount"));
        return new LevelModeSetup
        {
            Area = Around([..s_Shared, ..s_Base1.Areas, ..s_Base2.Areas]),
            Bases = [s_Base1, s_Base2],
            Flags = m_Points.Where(p_P => !p_P.Bool("UnableToChangeTeam")).OrderBy(p_P => p_P.Integer("Index")).Select(Point).ToArray(),
            Tickets = s_Tickets.DefaultIfEmpty(0).Max(),
        };
    }

    /// <summary>All squads can appear at the same places, which are split into four groups by where they are.</summary>
    private LevelModeSetup Deathmatch()
    {
        var s_Rings = Areas().Take(1).SelectMany(Rings).ToList();
        var s_Spawns = m_Points.Where(p_P => p_P.Text("InitialOwnerTeam") != c_Neutral).SelectMany(p_P => Point(p_P).Spawns).DistinctBy(p_S => (p_S[0], p_S[1], p_S[3]))
            .OrderBy(p_S => p_S[0]).ThenBy(p_S => p_S[1]).ToArray();
        if (s_Spawns.Length < c_Zones)
            throw new BuildException(BuildError.Unsupported, $"The level has {s_Spawns.Length} places for squads to appear at, fewer than {c_Zones}.");

        var s_Area = Around(s_Rings);
        var (s_West, s_East) = (s_Area.Min(p_C => p_C[0]), s_Area.Max(p_C => p_C[0]));
        var (s_South, s_North) = (s_Area.Min(p_C => p_C[1]), s_Area.Max(p_C => p_C[1]));
        var s_Zones = new List<LevelModeZone>();
        var s_Half = s_Spawns.Length / 2;
        var s_X = (s_Spawns[s_Half - 1][0] + s_Spawns[s_Half][0]) / 2;
        foreach (var (s_Side, s_From, s_To) in new[] { (s_Spawns[..s_Half], s_West, s_X), (s_Spawns[s_Half..], s_X, s_East) })
        {
            var s_Along = s_Side.OrderBy(p_S => p_S[1]).ToArray();
            var s_Middle = s_Along.Length / 2;
            var s_Z = (s_Along[s_Middle - 1][1] + s_Along[s_Middle][1]) / 2;
            s_Zones.Add(new LevelModeZone { Corners = [[s_From, s_South], [s_To, s_South], [s_To, s_Z], [s_From, s_Z]], Spawns = s_Along[..s_Middle] });
            s_Zones.Add(new LevelModeZone { Corners = [[s_From, s_Z], [s_To, s_Z], [s_To, s_North], [s_From, s_North]], Spawns = s_Along[s_Middle..] });
        }

        return new LevelModeSetup { Area = s_Area, Zones = [..s_Zones] };
    }

    /// <summary>
    /// The bases of a rush in their order. A trigger counts the crates of each that are destroyed. When it is turned on it
    /// opens the spawns of the defenders, and at the end it opens those of the attackers at the next base, and turns on the
    /// next trigger.
    /// </summary>
    private List<Stage> Stages()
    {
        IEnumerable<DbxInstance> Did(DbxInstance p_From, string p_Event, string p_Does, string p_Type) =>
            m_Out[p_From.Id].Where(p_E => p_E.Name == p_Event && p_E.Does == p_Does).Select(p_E => Find(p_E.To)).OfType<DbxInstance>().Where(p_I => p_I.Type == p_Type);

        const string c_Trigger = "MultipleTriggerEntityData", c_Point = "CapturePointEntityData";
        var s_Crates = m_Objects.Where(p_I => p_I.Type == c_Trigger).ToDictionary(p_T => p_T.Id, p_T => m_In[p_T.Id].Where(p_E => p_E is { Name: "onDestroyed", Does: "Trigger" })
            .Select(p_E => Find(p_E.From)).OfType<DbxInstance>().Where(p_I => p_I.Type == "ReferenceObjectData").DistinctBy(p_I => p_I.Id).ToList(), StringComparer.OrdinalIgnoreCase);
        DbxInstance? Next(DbxInstance p_Trigger) => Did(p_Trigger, "OnTrigger", "Enable", c_Trigger).FirstOrDefault(p_T => s_Crates[p_T.Id].Count > 0);

        var s_Triggers = m_Objects.Where(p_I => p_I.Type == c_Trigger && s_Crates[p_I.Id].Count > 0).ToList();
        var s_Later = s_Triggers.Select(Next).OfType<DbxInstance>().Select(p_T => p_T.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var s_Chain = new List<DbxInstance>();
        for (var s_Trigger = s_Triggers.FirstOrDefault(p_T => !s_Later.Contains(p_T.Id) && Next(p_T) != null); s_Trigger != null && !s_Chain.Contains(s_Trigger); s_Trigger = Next(s_Trigger))
            s_Chain.Add(s_Trigger);
        if (s_Chain.Count == 0)
            return [];

        // The spawns that are open from the start have no event that opens them.
        var s_Defenders = s_Chain.Select(p_T => Did(p_T, "OnEnabled", "Enable", c_Point).FirstOrDefault()).ToList();
        var s_Defending = s_Defenders.OfType<DbxInstance>().FirstOrDefault()?.Text("InitialOwnerTeam");
        var s_First = m_Points.Where(p_P => !m_In[p_P.Id].Any(p_E => p_E.Does == "Enable")).OrderByDescending(p_P => m_In[p_P.Id].Any(p_E => p_E.Does == "Disable")).ToList();
        s_Defenders[0] ??= s_First.FirstOrDefault(p_P => p_P.Text("InitialOwnerTeam") == s_Defending);
        var s_Attackers = s_First.FirstOrDefault(p_P => p_P.Text("InitialOwnerTeam") != s_Defending);

        var s_Stages = new List<Stage>();
        foreach (var (i, s_Trigger) in s_Chain.Index())
        {
            if (s_Attackers == null || s_Defenders[i] is not { } s_Point)
                throw new BuildException(BuildError.Unsupported, $"The level has no spawns for a team at base {i + 1}.");

            s_Stages.Add(new Stage(s_Crates[s_Trigger.Id].OrderBy(Letter, StringComparer.Ordinal).ToList(), s_Attackers, s_Point));
            // The attackers can also keep the spawns of the base before.
            s_Attackers = Did(s_Trigger, "OnTrigger", "Enable", c_Point).FirstOrDefault(p_P => p_P.Text("InitialOwnerTeam") != s_Defending) ?? s_Attackers;
        }

        return s_Stages;
    }

    /// <summary>The letter that the map shows at a crate.</summary>
    private string Letter(DbxInstance p_Crate) => m_Objects.Where(p_I => p_I.Type == "MapMarkerEntityData")
        .OrderBy(p_I => Vector3.DistanceSquared(p_I.Transform().Translation, p_Crate.Transform().Translation)).FirstOrDefault()?.Text("Name") ?? "";

    private (string Mode, LevelModeSetup Setup, List<ImportedVehicle> Vehicles) Rush(List<Stage> p_Stages)
    {
        var s_Attacking = p_Stages[0].Attackers.Text("InitialOwnerTeam");
        // Each team has an area for each base.
        List<double[][]>[] Of(bool p_IsAttacking) => Areas().Where(p_A => p_A.Text("Team") == s_Attacking == p_IsAttacking).Select(p_A => Rings(p_A).ToList()).ToArray();
        var (s_AttackerAreas, s_DefenderAreas) = (Of(true), Of(false));
        double[][][] Area(List<double[][]>[] p_Areas, int p_Stage) => p_Areas.Length == 0 ? [] : [..p_Areas[System.Math.Min(p_Stage, p_Areas.Length - 1)]];

        var s_Setup = new LevelModeSetup
        {
            Area = Around(s_AttackerAreas.Concat(s_DefenderAreas).SelectMany(p_A => p_A)),
            Stages = p_Stages.Select((p_Stage, i) => new LevelModeStage
            {
                Stations = p_Stage.Crates.Take(2).Select(Station).ToArray(),
                Attackers = Point(p_Stage.Attackers).Spawns,
                Defenders = Point(p_Stage.Defenders).Spawns,
                AttackerAreas = Area(s_AttackerAreas, i),
                DefenderAreas = Area(s_DefenderAreas, i),
            }).ToArray(),
            Tickets = m_Objects.Where(p_I => p_I.Type == "LifeCounterEntityData" && p_I.Text("TeamId") == s_Attacking).Select(p_I => p_I.Integer("LifeTresholdValues")).DefaultIfEmpty(75).Max(),
        };

        // The vehicles of a later base would stand there from the start, behind the lines of the other team.
        LaterVehicles = Placed(p_Spawn => !IsOn(p_Spawn) && !IsEmplacement(p_Spawn)).Count();
        var s_Vehicles = Placed(p_Spawn => IsOn(p_Spawn) || IsEmplacement(p_Spawn))
            .Select(p_V => p_V with { Team = m_Owners[p_V.Id].FirstOrDefault() is { } s_Owner ? s_Owner.Text("InitialOwnerTeam") == s_Attacking ? 0 : 1 : null }).ToList();
        return (s_Setup.Stages.All(p_S => p_S.Stations.Length == 1) ? "SquadRush0" : "RushLarge0", s_Setup, s_Vehicles);
    }

    /// <summary>The place of a station for that of a crate. The front of a crate is the way it faces, and that of a station is its back.</summary>
    private static double[] Station(DbxInstance p_Crate)
    {
        const double c_Turn = 180;
        var s_Place = Place(p_Crate.Transform());
        s_Place[2] += s_Place[2] > 0 ? -c_Turn : c_Turn;
        return s_Place;
    }

    private static bool IsOn(DbxInstance p_Spawn) => p_Spawn.Bool("Enabled");
    private static bool IsEmplacement(DbxInstance p_Spawn) => p_Spawn.Reference("Vehicle")?.Contains(c_Emplacements, StringComparison.OrdinalIgnoreCase) == true;

    private IEnumerable<ImportedVehicle> Placed(Func<DbxInstance, bool> p_Takes) =>
        from s_Spawn in m_Objects
        where s_Spawn.Type == "VehicleSpawnEntityData" && !s_Spawn.Text("Name").Contains(c_Victory, StringComparison.OrdinalIgnoreCase) && p_Takes(s_Spawn)
        let s_Vehicle = s_Spawn.Reference("Vehicle") is { } s_Reference ? DbxPartition.Split(s_Reference).Partition : null
        where s_Vehicle != null
        select new ImportedVehicle(s_Spawn.Id, s_Vehicle[(s_Vehicle.LastIndexOf('/') + 1)..].ToLowerInvariant(), s_Spawn.Transform(),
            RespawnTime: s_Spawn.Float("SpawnDelay") is > 0 and var s_Delay ? s_Delay : null);

    private DbxInstance? Find(string p_Id) => m_Points.Count == 0 ? null : m_Points[0].Partition.Find(p_Id);

    private LevelModeBase Point(DbxInstance p_Point) => new()
    {
        At = Place(p_Point.Transform()),
        Spawns = m_Content.FollowAll(p_Point, "Spawners").SelectMany(p_Spawner => m_Content.FollowAll(p_Spawner, "AlternativeSpawnPoints"))
            .Select(p_Spawn => Place(p_Spawn.Transform())).ToArray(),
        // Some points are taken in a box, and have a radius of next to nothing.
        Radius = System.Math.Max(p_Point.Float("CaptureRadius"), 10),
    };

    /// <summary>The point of a base hangs in the air, where its icon is.</summary>
    private static LevelModeBase Lower(LevelModeBase p_Base)
    {
        if (p_Base.Spawns.Length > 0)
            p_Base.At[3] = p_Base.Spawns.Average(p_Spawn => p_Spawn[3]);
        return p_Base;
    }

    /// <summary>The areas that soldiers may not leave, in the order of the numbers in their names, which is the order they are used in.</summary>
    private IEnumerable<DbxInstance> Areas() => m_Objects.Where(p_I => p_I.Type == "CombatAreaTriggerEntityData" && Rings(p_I).Any())
        .OrderBy(p_I => int.TryParse(string.Concat(p_I.Text("Name").Where(char.IsAsciiDigit)), CultureInfo.InvariantCulture, out var s_Number) ? s_Number : int.MaxValue);

    /// <summary>
    /// Deep water has an area that kills those who stay. A minefield is a trigger that sets off damage in the same box, as is the
    /// bottom of a gorge. The damage that a falling house does has no such trigger, and the area that keeps the attackers from the
    /// next crates for a while asks for their team first.
    /// </summary>
    private IEnumerable<LevelModeDeathArea> DeathAreas()
    {
        var s_Triggers = m_Objects.Where(p_I => p_I.Type == "AreaTriggerEntityData" && p_I.Bool("Enabled")).Select(p_I => p_I.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return m_Objects.Where(p_I => p_I.Bool("Enabled")).SelectMany(p_I => p_I.Type switch
        {
            "DeathAreaTriggerEntityData" => m_Content.FollowAll(p_I, "Geometry").Select(p_G => Box(p_G, p_I.Float("TimeToReturn"), p_I.Float("Damage"))),
            "DamageAreaTriggerEntityData" when p_I.Bool("DamageSoldiers") && m_In[p_I.Id].Any(p_E => HurtsAll(p_E, s_Triggers)) => [Box(m_Content.Follow(p_I, "Area"), 0, p_I.Float("DamagePerSecond"))],
            _ => [],
        }).OfType<LevelModeDeathArea>();
    }

    /// <summary>Whether an event hurts everyone who enters one of the triggers.</summary>
    internal static bool HurtsAll(Event p_Event, IReadOnlySet<string> p_Triggers) => p_Event is { Name: "OnEnter", Does: "DamageArea" } && p_Triggers.Contains(p_Event.From);

    /// <summary>The extents of a box are the lengths of its sides. None for another shape.</summary>
    internal static LevelModeDeathArea? Box(DbxInstance? p_Box, double p_Seconds, double p_Damage)
    {
        if (p_Box?.Type != "AabbGeometryEntityData" || p_Box.Field("Extents")?.Floats() is not [var x, var y, var z, ..])
            return null;

        var s_Transform = p_Box.Transform();
        double[] At(float p_X, float p_Z) => Vector3.Transform(new Vector3(p_X * x / 2, 0, p_Z * z / 2), s_Transform) is var s_At ? [s_At.X, s_At.Z] : [];
        return new LevelModeDeathArea([At(-1, -1), At(1, -1), At(1, 1), At(-1, 1)], s_Transform.Translation.Y - y / 2, s_Transform.Translation.Y + y / 2, p_Seconds, p_Damage);
    }

    /// <summary>The corners of each part of an area: a ring of objects of which each names the next.</summary>
    private IEnumerable<double[][]> Rings(DbxInstance p_Area)
    {
        const string c_Player = "UAV";
        return m_Content.FollowAll(p_Area, "Geometry").Where(p_G => !p_G.Text("Name").StartsWith(c_Player, StringComparison.Ordinal))
            .Select(p_G => AmbienceReader.Ring(m_Content, p_G).Select(p_At => new double[] { p_At.X, p_At.Z }).ToArray()).Where(p_R => p_R.Length >= 3);
    }

    /// <summary>One ring stays as it is, and several get one around all of them, their convex hull.</summary>
    public static double[][] Around(IEnumerable<double[][]> p_Rings)
    {
        var s_Rings = p_Rings.ToList();
        if (s_Rings.Count == 0)
            throw new BuildException(BuildError.Unsupported, "The level has no combat area.");
        if (s_Rings.Count == 1)
            return s_Rings[0];

        var s_Corners = s_Rings.SelectMany(p_R => p_R).DistinctBy(p_C => (p_C[0], p_C[1])).OrderBy(p_C => p_C[0]).ThenBy(p_C => p_C[1]).ToList();
        List<double[]> Side(IEnumerable<double[]> p_Corners)
        {
            var s_Side = new List<double[]>();
            foreach (var s_Corner in p_Corners)
            {
                while (s_Side.Count >= 2 && Turn(s_Side[^2], s_Side[^1], s_Corner) <= 0)
                    s_Side.RemoveAt(s_Side.Count - 1);
                s_Side.Add(s_Corner);
            }

            return s_Side[..^1];
        }

        return [..Side(s_Corners), ..Side(s_Corners.AsEnumerable().Reverse())];

        static double Turn(double[] p_A, double[] p_B, double[] p_C) => (p_B[0] - p_A[0]) * (p_C[1] - p_A[1]) - (p_B[1] - p_A[1]) * (p_C[0] - p_A[0]);
    }

    /// <summary>A place of a game mode: x, z, the turn around the up axis and the height.</summary>
    private static double[] Place(Matrix4x4 p_Transform)
    {
        var s_At = p_Transform.Translation;
        return [s_At.X, s_At.Z, StableMath.Atan2(p_Transform.M31, p_Transform.M33) * 180 / System.Math.PI, s_At.Y];
    }
}
