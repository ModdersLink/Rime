using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <remarks>This part has Capture the Flag. Its logic and the prefabs of its flags are from the expansion that has the mode.</remarks>
public partial class LevelModes
{
    /// <summary>The fields and events of the logic of Capture the Flag for the flag of one team.</summary>
    /// <param name="Carrier">The transform of the player who carries the flag.</param>
    /// <param name="Home">The place of the flag in its base.</param>
    /// <param name="Now">The place where the flag is.</param>
    /// <param name="Taken">A player takes the flag.</param>
    /// <param name="Carried">The logic knows the carrier.</param>
    /// <param name="Captured">The carrier brought the flag to the other base.</param>
    /// <param name="CarrierKilled">The carrier died and drops the flag.</param>
    /// <param name="CarrierLeft">The carrier left the game and drops the flag.</param>
    /// <param name="Entered">Somebody enters the area of the base.</param>
    /// <param name="EnteredWithoutFlag">Somebody enters it while the flag is away.</param>
    /// <param name="NoSquadSpawn">The area around the base where nobody spawns at a squad member.</param>
    sealed record FlagLinks(int Carrier, int Home, int Now, int Taken, int Carried, int Captured, int CarrierKilled, int CarrierLeft,
        int Returned, int Entered, int EnteredWithoutFlag, int NoSquadSpawn);

    static readonly FlagLinks s_USFlag = new(Carrier: 630047623, Home: -976951632, Now: 1147285225, Taken: -1917953078,
        Carried: -755148629, Captured: 2065311536, CarrierKilled: -199583127, CarrierLeft: 17868616, Returned: -819020687,
        Entered: -516790446, EnteredWithoutFlag: -1792580511, NoSquadSpawn: -1656231491);

    static readonly FlagLinks s_RUFlag = new(Carrier: -1124265884, Home: -718953965, Now: 1021083082, Taken: -1550566455,
        Carried: -268461912, Captured: 1332957811, CarrierKilled: -1474911638, CarrierLeft: 1720745323, Returned: 1658362802,
        Entered: 535387281, EnteredWithoutFlag: -678193502, NoSquadSpawn: -1656231490);

    static void CaptureTheFlag(Map p_Map, LevelModeSetup p_Setup)
    {
        const int c_Captures = -989936236;
        const int c_RoundTime = -1887631159;

        p_Map.IsCaptureTheFlag = true;
        var s_Logic = p_Map.Prefab("logic", c_Setups + "full_ctf_prototype");
        p_Map.Area("area us", p_Setup.Area, s_Logic, c_AreaTeam1);
        p_Map.Area("area ru", p_Setup.Area, s_Logic, c_AreaTeam2);
        p_Map.Set(s_Logic, c_Captures, p_Map.Score("captures", p_Setup.Tickets));
        p_Map.Set(s_Logic, c_RoundTime, 60f * p_Map.Score("minutes", 20));

        FlagBase(p_Map, s_Logic, "us", TeamId.Team1, p_Setup.Bases[0], s_USFlag);
        FlagBase(p_Map, s_Logic, "ru", TeamId.Team2, p_Setup.Bases[1], s_RUFlag);
    }

    /// <summary>The flag of a team with its spawns and vehicles, connected as in the levels of the game that have the mode.</summary>
    static void FlagBase(Map p_Map, ICtrRef<IDataContainer> p_Logic, string p_Side, TeamId p_Team, LevelModeBase p_Start, FlagLinks p_Links)
    {
        const int c_Carrier = 1015636629;
        const int c_Home = -1224218045;
        const int c_Now = 1750810138;
        const int c_Taken = 2071203444;
        const int c_Carried = -818852299;
        const int c_Dropped = 1751632697;
        const int c_Entered = 403811572;
        const int c_EnteredWithoutFlag = 332644057;
        const double c_NoSquadSpawn = 12;

        var s_Flag = p_Map.Ready.FirstOrDefault(p_Object => p_Object.Type == "ctf" && Team(p_Object) == p_Team);
        var s_Base = p_Map.Ready.FirstOrDefault(p_Object => p_Object.Type == "base" && Team(p_Object) == p_Team);
        var s_At = s_Flag?.Place ?? p_Start.At;
        var s_Spawns = s_Base == null ? p_Start.Spawns : p_Map.SpawnPlaces(s_Base.Id);

        var s_Owner = p_Map.SpawnPrefab("flag " + p_Side, $"xp5/gameplay/ctf_{p_Side}_base", p_Side, s_Base, s_At,
            $"xp5/gameplay/capturepointprefab_hq_{p_Side}_ctf");
        p_Map.Set(s_Owner, c_BaseView, p_Map.Deployment(p_Side, s_Spawns.FirstOrDefault() ?? s_At));
        p_Map.Spawns("spawn " + p_Side, s_Spawns, [(s_Owner, s_BaseSpawns)], p_Team);

        // The prefab has no link for vehicles, so they stand alone.
        if (s_Base != null)
        {
            foreach (var s_Vehicle in VehiclesOf(p_Map.Ready, s_Base.Id))
                Vehicle(p_Map, s_Vehicle);
        }

        double[][] s_Corners = [[-1, -1], [-1, 1], [1, 1], [1, -1]];
        var s_Around = s_Corners.Select(p_Corner => new[] { s_At[0] + p_Corner[0] * c_NoSquadSpawn, s_At[1] + p_Corner[1] * c_NoSquadSpawn });
        p_Map.Link(p_Logic, p_Links.NoSquadSpawn, p_Map.Shape("no squad spawn " + p_Side, [..s_Around]));

        const EventConnectionTargetType c_Both = EventConnectionTargetType.EventConnectionTargetType_ClientAndServer;
        const EventConnectionTargetType c_Networked = EventConnectionTargetType.EventConnectionTargetType_NetworkedClientAndServer;

        p_Map.Feed(p_Logic, p_Links.Carrier, s_Owner, c_Carrier);
        p_Map.Feed(s_Owner, c_Home, p_Logic, p_Links.Home);
        p_Map.Feed(s_Owner, c_Now, p_Logic, p_Links.Now);

        p_Map.Connect(new Output(p_Logic, Id("OnRoundStarts")), s_Owner, Id("OnRoundStarts"));
        p_Map.Connect(new Output(p_Logic, p_Links.Carried), s_Owner, c_Carried);
        p_Map.Connect(new Output(p_Logic, p_Links.Captured), s_Owner, Id("OnSameTrackedPlayer"), c_Both);
        p_Map.Connect(new Output(p_Logic, p_Links.CarrierKilled), s_Owner, c_Dropped, c_Both);
        p_Map.Connect(new Output(p_Logic, p_Links.CarrierLeft), s_Owner, c_Dropped, c_Both);

        p_Map.Connect(new Output(s_Owner, c_Taken), p_Logic, p_Links.Taken, c_Both);
        p_Map.Connect(new Output(s_Owner, Id("FlagReturned")), p_Logic, p_Links.Returned);
        p_Map.Connect(new Output(s_Owner, c_Entered), p_Logic, p_Links.Entered, c_Networked);
        p_Map.Connect(new Output(s_Owner, c_EnteredWithoutFlag), p_Logic, p_Links.EnteredWithoutFlag);
    }
}
