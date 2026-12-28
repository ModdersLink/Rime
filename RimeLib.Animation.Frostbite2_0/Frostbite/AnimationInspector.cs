using System;
using System.Buffers.Binary;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Rime.Serialization.Types;
using RimeLib;
using RimeLib.Animation;
using RimeLib.Animation.EA.Types;
using RimeLib.Animation.Frostbite2_0.EA.Compression.Vbr;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using AntPackagingType = Rime.Serialization.Frostbite2_0.AntPackagingType;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    /// <summary>
    /// Follows the animation references of a partition the way AnimationManager and the Ant asset resolver do.
    ///
    /// A packed asset id selects a project of the level, a package slot of that project and a 20-bit index. The engine
    /// looks for the package's bank by name and gives up when it is not loaded. In a non-static bank the index is first
    /// a registration ordinal; only a miss goes to the resolver, which looks the index up as a key. A static bank has
    /// no ordinals. Imports between records always go through the resolver by key. Static-bit keys go to static
    /// storage whatever bank they came from, the first registration wins. Other keys go to bundle storage, the last
    /// registration wins.
    /// </summary>
    public partial class AnimationInspector : IAnimationInspector
    {
        public EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2_0 };

        public AnimationInspection? Inspect(IEngineMounter p_Mounter, AnimationInspectionRequest p_Request, out string? p_Error) =>
            Run(p_Mounter, p_Request, out p_Error).Result;

        /// <summary>
        /// The last inspection of each mounted game. The page of a weapon inspects it, and each build of its motions needs the
        /// same inspection again.
        /// </summary>
        private static readonly ConditionalWeakTable<IEngineMounter, Inspection> s_LastInspections = new();

        /// <summary>Inspects, unless the last inspection of the game was the same and nothing was mounted since.</summary>
        private static Inspection Run(IEngineMounter p_Mounter, AnimationInspectionRequest p_Request, out string? p_Error)
        {
            string Key() => $"{p_Mounter.GetMountedSuperbundles().Count()}/{p_Mounter.GetMountedBundles().Count()}/{JsonSerializer.Serialize(p_Request)}";

            p_Error = null;
            if (s_LastInspections.TryGetValue(p_Mounter, out var s_Run) && s_Run.Key == Key())
                return s_Run;

            s_Run = new Inspection(p_Mounter, p_Request);
            s_Run.Result = s_Run.Run(out p_Error);
            s_Run.Key = Key();
            if (s_Run.Result != null)
                s_LastInspections.AddOrUpdate(p_Mounter, s_Run);

            return s_Run;
        }

        private sealed class Bank
        {
            public int ProjectId { get; init; }
            public int Slot { get; init; }
            public IAntPackageAsset Package { get; init; } = null!;
            public AntBankFile.Location Location { get; init; } = null!;
            public AssetBank? Assets { get; init; }
            public string? Error { get; init; }
            public bool Static { get; init; }

            /// <summary>Records before this index have no static-bit key, so the engine cannot skip them as duplicates.</summary>
            public int OrdinalLimit { get; init; }

            public List<Record> Records { get; } = new();
            public bool ListContents { get; set; }
        }

        private sealed class Record
        {
            public Bank Bank { get; init; } = null!;
            public int Index { get; init; }
            public AntObject Object { get; init; } = null!;
            public uint Key => Object.InstanceId.ReferenceIndex;
            public string Id => $"{Bank.ProjectId}:{Bank.Slot}:{Index}";

            private RimeLib.Animation.EA.GenericData.Instance? m_Stored;

            /// <summary>The record as the bank stores it.</summary>
            public RimeLib.Animation.EA.GenericData.Instance Stored => m_Stored ??= Bank.Assets!.Archive.ReadObject(Index);

            /// <summary>Every non-null key reference the record holds.</summary>
            public List<Import> Imports { get; init; } = null!;
        }

        private sealed record Import(string Field, IdRefBase Ref)
        {
            public uint Key => Ref.ReferenceId.ReferenceIndex;
            public string Expects => Ref.GetType().GetGenericArguments()[0].Name;
        }

        /// <summary>A reference found in the subject, resolved once all banks it needs are loaded.</summary>
        private sealed class Pending
        {
            public string Instance { get; init; } = "";
            public string InstanceType { get; init; } = "";
            public string Path { get; init; } = "";
            public string Kind { get; init; } = "";
            public int? AssetId { get; init; }
            public int? EnumerationValue { get; init; }
            public string? Package { get; init; }

            /// <summary>Whether to list the package's records. Packages that only load with a bundle of the level are loaded for key lookups.</summary>
            public bool List { get; init; }

            public List<AnimationOwner> Owners { get; init; } = new();
        }

        /// <summary>A parsed bank and every non-null key reference of each of its objects.</summary>
        private sealed record LoadedBank(AssetBank Assets, List<List<Import>> Imports);

        /// <summary>
        /// The banks of the last inspection, by the hash of their stored bytes. The static bank takes a second to parse and is
        /// the same in every level.
        /// </summary>
        private static Dictionary<string, LoadedBank> s_LastBanks = new();

        /// <summary>
        /// A record on the way to the clips of a weapon. The rest of the step only names where a clip was found: the chooser
        /// of the weapon's branch, the layer of the outermost layers controller, the sequence and the inner layers controller
        /// that adds the clip. Master is the sequence that gives a blend array its time, and whether this is the first clip of
        /// that array. Class is the chooser of the weapon class's branch, in first person.
        /// </summary>
        private record struct Step(Record Record, Record? Chooser = null, (Record Layers, int Index)? Layer = null, (Record Record, bool Master)? Sequence = null,
            Record? AddedIn = null, (Record Record, bool IsFirst)? Master = null, Record? Class = null);

        /// <summary>Where a weapon plays a clip controller. A clip can have several views, layers and sequences.</summary>
        private sealed class ClipUse(Record p_Chooser)
        {
            public Record Chooser { get; } = p_Chooser;
            public List<string> Views { get; } = new();
            public List<AnimationClipLayer> Layers { get; } = new();
            public List<(Record Record, bool Master)> Sequences { get; } = new();
            public HashSet<(Record Record, bool IsFirst)> Masters { get; } = new();
            public Record? AddedIn { get; set; }
        }

        private sealed partial class Inspection
        {
            private const uint c_StaticKeyBit = 0x80000;
            private const int c_NullAssetId = -1;
            private const int c_ReservedAssetId = -2;
            private const string c_WeaponsSuperbundle = "win32/weapons";

            // Animatable::getControllerTiming converts controller ticks to seconds at this rate.
            private const float c_TicksPerSecond = 60.0f;
            private const uint c_AdditiveBlend = 1;

            /// <summary>Holds the third-person motions of a weapon that fires single shots.</summary>
            private const string c_SingleShots = "MP_SingleFire_ContextDatabase";

            private static readonly int c_OnAnimatableCreated = unchecked((int)Utils.HashQuick("OnAnimatableCreated"));

            private static readonly (string View, int Event)[] c_ViewEvents =
            {
                ("firstPerson", unchecked((int)Utils.HashQuick("RegisterAnimatableComponent1p"))),
                ("thirdPerson", unchecked((int)Utils.HashQuick("RegisterAnimatableComponent3p"))),
            };

            private readonly IEngineMounter m_Mounter;
            private readonly AnimationInspectionRequest m_Request;
            private readonly IPartitionConverter m_Converter;

            private readonly Dictionary<GUID, DatabasePartitionBase?> m_Partitions = new();
            private readonly List<AnimationProject> m_Projects = new();
            private readonly Dictionary<int, IAntProjectAsset> m_ActiveProjects = new();
            private readonly Dictionary<(int, int), IAntPackageAsset?> m_Slots = new();
            private readonly Dictionary<(int, int), Bank> m_Banks = new();
            private readonly Dictionary<string, (AntBankFile.Location Location, LoadedBank? Bank, string? Error)> m_Blobs =
                new(StringComparer.OrdinalIgnoreCase);

            private readonly Dictionary<string, LoadedBank> m_LoadedBanks = new();
            private readonly Dictionary<uint, List<Record>> m_ByKey = new();
            private readonly Dictionary<string, Record> m_ById = new();
            private readonly Dictionary<uint, List<(Record User, Import Import)>> m_Users = new();
            private readonly Dictionary<Type, PropertyInfo[]> m_Properties = new();
            private readonly Dictionary<Record, (int Down, int Up)> m_Expanded = new();
            private readonly List<string> m_Notes = new();

            /// <summary>The clip controllers that the subject's weapons can reach, those of the weapon and those it shares with others.</summary>
            private readonly HashSet<Record> m_Reached = new();

            /// <summary>The names of the signals that the subject never sets.</summary>
            private readonly HashSet<string> m_NeverSet = new();

            /// <summary>The request, and how much was mounted after the run.</summary>
            public string? Key { get; set; }

            public AnimationInspection? Result { get; set; }

            public Inspection(IEngineMounter p_Mounter, AnimationInspectionRequest p_Request)
            {
                m_Mounter = p_Mounter;
                m_Request = p_Request;
                m_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(p_Mounter.GetEngineType());
            }

            public AnimationInspection? Run(out string? p_Error)
            {
                p_Error = null;

                var s_Level = LoadPartition(m_Request.Level);
                if (s_Level?.Instances.OfType<ILevelData>().FirstOrDefault() is not { } s_LevelData)
                {
                    p_Error = s_Level == null ? $"Level partition '{m_Request.Level}' is not mounted." : $"'{m_Request.Level}' holds no LevelData.";
                    return null;
                }

                var s_Subject = LoadPartition(m_Request.Subject);
                if (s_Subject == null)
                {
                    p_Error = $"Subject partition '{m_Request.Subject}' is not mounted.";
                    return null;
                }

                if (!Sets(s_Subject, AnimatedFireEnum.AnimatedFireHoldAndRelease, AnimatedFireEnum.AnimatedFireDelayedSingleShot))
                    m_NeverSet.Add("Game.Weapon.FireHoldAndRelease");

                if (!Sets(s_Subject, AnimatedFireEnum.AnimatedFireSingle))
                    m_NeverSet.Add("Game.Weapon.FireSingle");

                var s_MountsBundles = !string.IsNullOrWhiteSpace(m_Request.Configuration);

                if (s_MountsBundles)
                    MountGameBundles(s_Subject);

                ReadProjects(s_LevelData);

                var s_Pending = FindReferences(s_Subject);

                if (s_MountsBundles)
                    MountPackageChunks(s_Pending);

                foreach (var s_Project in m_ActiveProjects)
                {
                    for (var s_Slot = 0; s_Slot < s_Project.Value.PackageAssets.Count; ++s_Slot)
                    {
                        if (SlotPackage(s_Project.Key, s_Slot)?.PackagingType == Rime.Serialization.Types.AntPackagingType.AntPackagingType_Static)
                            GetBank(s_Project.Key, s_Slot);
                    }
                }

                var s_References = new List<(Pending Pending, int? ProjectId, int? Slot)>();

                foreach (var s_Reference in s_Pending)
                {
                    if (s_Reference.Package == null)
                    {
                        s_References.Add((s_Reference, null, null));

                        if (s_Reference.AssetId is { } s_Id && Unpack(s_Id) is { } s_Parts && SlotPackage(s_Parts.ProjectId, s_Parts.Slot) != null)
                            GetBank(s_Parts.ProjectId, s_Parts.Slot);

                        continue;
                    }

                    var s_Matches = PackageSlots(s_Reference.Package!).ToList();

                    if (s_Matches.Count == 0)
                        s_References.Add((s_Reference, null, null));

                    foreach (var (s_ProjectId, s_Slot) in s_Matches)
                    {
                        s_References.Add((s_Reference, s_ProjectId, s_Slot));

                        if (s_Reference.List)
                            GetBank(s_ProjectId, s_Slot).ListContents = true;
                        else
                            GetBank(s_ProjectId, s_Slot);
                    }
                }

                s_LastBanks = m_LoadedBanks;

                var s_Rows = new List<AnimationReference>();

                foreach (var (s_Reference, s_ProjectId, s_Slot) in s_References)
                    s_Rows.Add(Resolve(s_Reference, s_ProjectId, s_Slot));

                foreach (var s_Bank in m_Banks.Values.Where(p_Bank => p_Bank.ListContents).ToList())
                {
                    foreach (var s_Record in s_Bank.Records)
                        Expand(s_Record, 1, m_Request.Depth);
                }

                var s_Actors = new List<(AnimationActor Actor, Record? Root)>();

                if (!string.IsNullOrWhiteSpace(m_Request.Character))
                {
                    if (LoadPartition(m_Request.Character) is { } s_Character)
                        s_Actors = FindActors(s_Character);
                    else
                        m_Notes.Add($"Character partition '{m_Request.Character}' is not mounted.");
                }

                var s_Weapons = new List<AnimationWeapon>();

                foreach (var s_Row in s_Rows.Where(p_Row => p_Row.Kind == "antRef" && p_Row.Resolution.Nodes.Count == 1))
                {
                    if (RecordOf(s_Row.Resolution.Nodes[0]) is { Object: ant.WeaponAsset } s_Weapon && s_Weapons.All(p_Weapon => p_Weapon.Node != s_Weapon.Id))
                        s_Weapons.Add(Weapon(s_Weapon, s_Row.AssetId, s_Actors));
                }

                m_Notes.Add("Static data only. Users and targets are candidates; none of them shows which branch the game takes at runtime.");
                m_Notes.Add("Key lookups depend on the banks the game has loaded. This inspection loaded: "
                            + string.Join(", ", m_Banks.Values.Where(p_Bank => p_Bank.Assets != null).Select(p_Bank => $"{p_Bank.ProjectId}:{p_Bank.Slot} {p_Bank.Package.Name}")) + ".");

                var s_Nodes = new SortedDictionary<string, AnimationNode>(StringComparer.Ordinal);

                foreach (var s_Record in m_Expanded.Keys)
                    s_Nodes[s_Record.Id] = Node(s_Record);

                var s_Packages = m_Banks.Values
                    .OrderBy(p_Bank => p_Bank.ProjectId).ThenBy(p_Bank => p_Bank.Slot)
                    .Select(Package)
                    .ToList();

                return new AnimationInspection(m_Request, m_Projects, s_Packages, s_Rows, s_Nodes, s_Actors.Select(p_Actor => p_Actor.Actor).ToList(),
                    s_Weapons, s_Weapons.Count > 0 ? WeaponActions.English : null, m_Notes);
            }

            /// <summary>
            /// The character's view animatables. A component's OnAnimatableCreated event reaches the character entity as
            /// RegisterAnimatableComponent1p or RegisterAnimatableComponent3p (ClientCharacterEntity::onEvent). Server
            /// components are left out. Each actor comes with the record of its root controller.
            /// </summary>
            private List<(AnimationActor Actor, Record? Root)> FindActors(DatabasePartitionBase p_Character)
            {
                var s_Actors = new List<(AnimationActor Actor, Record? Root)>();

                foreach (var s_Connection in p_Character.Instances.OfType<IEntityBusData>().SelectMany(p_Bus => p_Bus.EventConnections))
                {
                    if (s_Connection.SourceEvent.Id != c_OnAnimatableCreated)
                        continue;

                    var s_View = c_ViewEvents.FirstOrDefault(p_Event => p_Event.Event == s_Connection.TargetEvent.Id).View;

                    if (s_View == null || Instance((CtrRefBase)s_Connection.Source) is not IAntAnimatableComponentData s_Component || s_Component.Realm == Realm.Realm_Server)
                        continue;

                    var s_Instance = ((DataContainerBase)s_Component).InstanceId.ToString();

                    if (s_Actors.Any(p_Actor => p_Actor.Actor.View == s_View && p_Actor.Actor.Instance == s_Instance))
                        continue;

                    var s_AssetId = s_Component.AnimationData.Animatable.Actor.AssetId;
                    var s_Actor = SingleAsset(s_AssetId);
                    var s_Root = SingleAsset(s_Component.AnimationData.RootController.AssetId);

                    if (s_Actor != null)
                        Expand(s_Actor, 0, 0);

                    if (s_Root != null)
                        Expand(s_Root, 0, 0);

                    s_Actors.Add((new AnimationActor(s_View, s_Instance, s_AssetId, s_Actor?.Id, s_Root?.Id), s_Root));
                }

                return s_Actors;
            }

            private Record? SingleAsset(int p_AssetId)
            {
                var s_Resolution = ResolveAssetId(p_AssetId);
                return s_Resolution.Nodes.Count == 1 ? RecordOf(s_Resolution.Nodes[0]) : null;
            }

            /// <summary>
            /// The clip controllers of a weapon. AnimatedSoldierWeapon::getAntWeaponInfo writes the values of the
            /// weapon's enumerators to the specific weapon and weapon class game states, and an IndexChooserController
            /// plays ChoiceAssetList[value] of the game state it reads. So from each view's root controller this follows
            /// every reference, except that a chooser on one of the two game states continues only with the weapon's
            /// branch, a context database only with the entries for the weapon's values, and a state flow only from its
            /// start node along the transitions that the weapon can take. A weapon clip is a clip controller
            /// reached through the branch of a specific weapon chooser, or through the context database of the single shots
            /// in third person, which has a clip for each weapon class and stance. Conditions on other game states, which
            /// gameplay sets at runtime, are not evaluated, except that a weapon without the fire type of a signal never sets
            /// that signal.
            /// The soldier's own movement in first person, such as a crawl or a vault, is chosen by the weapon class alone and
            /// added to the pose of the weapon. Those clips are listed too (<see cref="IsMovement"/>).
            /// </summary>
            private AnimationWeapon Weapon(Record p_Weapon, int? p_AssetId, List<(AnimationActor Actor, Record? Root)> p_Actors)
            {
                var s_Asset = (ant.WeaponAsset)p_Weapon.Object;
                var s_Specific = EnumeratorValue(s_Asset.WeaponEnum);
                var s_Class = EnumeratorValue(s_Asset.WeaponClassEnum);
                var s_Clips = new List<AnimationWeaponClip>();

                Expand(p_Weapon, 0, 0);

                if (s_Specific is not { } s_Weapon)
                {
                    m_Notes.Add($"WeaponAsset {p_Weapon.Id} has no resolved specific weapon enumerator, so its clips are not listed.");
                    return new AnimationWeapon(p_Weapon.Id, p_AssetId, null, s_Class?.Value, s_Clips);
                }

                if (p_Actors.All(p_Actor => p_Actor.Root == null))
                {
                    m_Notes.Add($"No view root controller of a character is known, so the clips of WeaponAsset {p_Weapon.Id} are not listed.");
                    return new AnimationWeapon(p_Weapon.Id, p_AssetId, s_Weapon.Value, s_Class?.Value, s_Clips);
                }

                var s_Choices = Choices(s_Asset);
                var s_Found = new OrderedDictionary<Record, ClipUse>();
                var s_Nodes = new HashSet<Record>();

                foreach (var (s_Actor, s_Root) in p_Actors.Where(p_Actor => p_Actor.Root != null))
                {
                    // Each record is visited once outside and once inside a weapon branch, in each layer of the
                    // outermost layers controller on the path, under each sequence, in each inner layers controller
                    // that adds it and under each master.
                    var s_Seen = new HashSet<(Record, bool, (Record, int)?, (Record, bool)?, Record?, (Record, bool)?, bool)>();
                    var s_Stack = new Stack<Step>();
                    s_Stack.Push(new Step(s_Root!));

                    while (s_Stack.TryPop(out var s_Step))
                    {
                        var s_Record = s_Step.Record;

                        if (!s_Seen.Add((s_Record, s_Step.Chooser != null, s_Step.Layer, s_Step.Sequence, s_Step.AddedIn, s_Step.Master, s_Step.Class != null)))
                            continue;

                        if (!Enterable(s_Record.Object, s_Choices))
                            continue;

                        if (s_Record.Object is ant.ClipControllerAsset)
                        {
                            m_Reached.Add(s_Record);

                            if ((s_Step.Chooser ?? (IsMovement(s_Record, s_Step.Class) ? s_Step.Class : null)) is not { } s_ClipChooser)
                                continue;

                            if (!s_Found.TryGetValue(s_Record, out var s_Use))
                                s_Found[s_Record] = s_Use = new ClipUse(s_ClipChooser);

                            s_Use.AddedIn ??= s_Step.AddedIn;

                            if (!s_Use.Views.Contains(s_Actor.View))
                                s_Use.Views.Add(s_Actor.View);

                            if (s_Step.Layer is var (s_Layers, s_LayerIndex) && Single(((ant.LayersControllerAsset)s_Layers.Object).ControllerAssets[s_LayerIndex]) is { } s_LayerEntry
                                && !s_Use.Layers.Any(p_Layer => p_Layer.View == s_Actor.View && p_Layer.Layers == s_Layers.Id && p_Layer.Index == s_LayerIndex))
                                s_Use.Layers.Add(new AnimationClipLayer(s_Actor.View, s_Layers.Id, AssetIdOf(s_Layers), s_LayerIndex, s_LayerEntry.Id));

                            if (s_Step.Sequence is { } s_Timing && !s_Use.Sequences.Contains(s_Timing))
                                s_Use.Sequences.Add(s_Timing);

                            if (s_Step.Master is { } s_ArrayMaster)
                                s_Use.Masters.Add(s_ArrayMaster);

                            continue;
                        }

                        if (s_Step.Layer == null && s_Record.Object is ant.LayersControllerAsset s_Outer)
                        {
                            for (var i = 0; i < s_Outer.ControllerAssets.Count; ++i)
                            {
                                if (Single(s_Outer.ControllerAssets[i]) is { } s_OuterEntry)
                                    s_Stack.Push(s_Step with { Record = s_OuterEntry, Layer = (s_Record, i), AddedIn = null });
                            }

                            continue;
                        }

                        if (s_Record.Object is ant.IndexChooserControllerAsset s_Index && TryChoose(s_Index, s_Choices, out var s_Branch))
                        {
                            var s_Chooser = s_Index.IndexAsset.ReferenceId.ReferenceIndex == s_Weapon.GameState ? s_Record : s_Step.Chooser;

                            if (s_Branch != null)
                            {
                                var s_IsClass = s_Actor.View == "firstPerson" && s_Index.IndexAsset.ReferenceId.ReferenceIndex == s_Class?.GameState;
                                s_Stack.Push(s_Step with { Record = s_Branch, Chooser = s_Chooser, Class = s_IsClass ? s_Record : s_Step.Class });
                            }

                            continue;
                        }

                        if (s_Record.Object is ant.ContextDatabaseAsset s_Database)
                        {
                            foreach (var s_Entry in s_Database.EntryAssets.OfType<ant.EntryAsset>().Where(p_Entry => Selectable(s_Database, p_Entry, s_Choices)))
                            {
                                if (Single(s_Entry.Asset) is { } s_Selected)
                                    s_Stack.Push(s_Step with { Record = s_Selected, Chooser = s_Database.ObjectName == c_SingleShots ? s_Record : s_Step.Chooser, AddedIn = null });
                            }

                            continue;
                        }

                        if (s_Record.Object is ant.ActorControllerAsset)
                        {
                            s_Step.Sequence = (s_Record, false);
                        }
                        else if (s_Record.Object is ant.SignalBlendArrayControllerAsset s_BlendArray && Single(s_BlendArray.MasterController) is { } s_Master)
                        {
                            s_Step.Sequence = (s_Master, true);
                            s_Step.Master ??= (s_Master, true);
                        }
                        else if (s_Record.Object is ant.StateFlowNodeControllerAsset)
                        {
                            s_Nodes.Add(s_Record);
                        }

                        // Below these the clip depends on the weapon alone, so the layers controller always adds this clip.
                        if (s_Record.Object is not (ant.SequenceContainerAsset or ant.ActorControllerAsset))
                            s_Step.AddedIn = null;

                        if (s_Record.Object is ant.StateFlowControllerAsset s_Flow)
                        {
                            if (Single(s_Flow.StartNode) is { } s_Start)
                                s_Stack.Push(s_Step with { Record = s_Start });

                            continue;
                        }

                        var s_NeverTaken = s_Record.Object is ant.StateFlowNodeControllerAsset s_Node ? NeverTaken(s_Node, s_Choices) : [];

                        foreach (var s_Import in s_Record.Imports)
                        {
                            if (Targets(s_Import) is not [var s_Target] || s_Target.Object is ant.AnimationAsset || s_NeverTaken.Contains(s_Target))
                                continue;

                            var s_IsLater = s_Record.Object is ant.BlendArrayAsset { Items: [{ } s_First, ..] } && Single(s_First.Clip) != s_Target;

                            s_Stack.Push(s_Step with
                            {
                                Record = s_Target,
                                AddedIn = Adds(s_Record, s_Target) ? s_Record : s_Step.AddedIn,
                                Master = s_IsLater && s_Step.Master is { } s_Outermost ? (s_Outermost.Record, false) : s_Step.Master
                            });
                        }
                    }
                }

                var s_NodeSequences = s_Nodes.ToDictionary(p_Node => p_Node, p_Node => PlayedSequences(p_Node, s_Choices));
                var s_Returns = Returns(s_NodeSequences, s_Choices);
                var s_Masters = s_Found.Values.SelectMany(p_Use => p_Use.Sequences).Where(p_Timing => p_Timing.Master).Select(p_Timing => p_Timing.Record).ToHashSet();

                foreach (var (s_Controller, s_Use) in s_Found)
                {
                    var s_FirstPerson = s_Use.Views.Contains("firstPerson");
                    var s_Sequences = s_Use.Sequences.Select(p_Timing => SequenceOf(p_Timing.Record, p_Timing.Master, s_FirstPerson, s_Controller, s_Returns))
                        .OfType<AnimationSequence>().ToList();
                    Keep(m_Played, s_Controller, s_Sequences.Where(p_Sequence => !s_Masters.Contains(RecordOf(p_Sequence.Id))));
                    Keep(m_Masters, s_Controller, s_Use.Masters.Where(p_Master => p_Master.IsFirst || m_Played[s_Controller].Count == 0)
                        .Select(p_Master => MasterTimes(p_Master.Record, s_FirstPerson, s_Returns)).OfType<AnimationSequence>());

                    Expand(s_Controller, 1, 0);
                    Expand(s_Use.Chooser, 0, 0);

                    foreach (var s_ClipLayer in s_Use.Layers)
                    {
                        Expand(RecordOf(s_ClipLayer.Layers), 0, 0);
                        Expand(RecordOf(s_ClipLayer.Node), 0, 0);
                    }

                    var s_Clip = (ant.ClipControllerAsset)s_Controller.Object;
                    var s_Seconds = s_Clip.NumTicks / c_TicksPerSecond;
                    var s_Additive = Single(s_Clip.Anim)?.Object is ant.AnimationAsset { Additive: true };
                    var (s_Action, s_Attachment, s_Stance) = IsMovement(s_Controller, s_Use.Chooser)
                        ? (WeaponActions.Movement(s_Use.Chooser.Object.ObjectName, s_Controller.Object.ObjectName), null, null)
                        : WeaponActions.Of(s_Use.Chooser.Object.ObjectName, s_Controller.Object.ObjectName);
                    // An additive clip without its layers shows a broken soldier. The crawls need a soldier who lies, layers or not.
                    var s_Alone = s_Additive && (WeaponActions.IsCrawl(s_Action)
                        || (s_Use.AddedIn == null && !s_Use.Layers.Any(p_Layer => Adds(RecordOf(p_Layer.Layers), RecordOf(p_Layer.Node)))));
                    s_Clips.Add(new AnimationWeaponClip(s_Controller.Id, s_Alone ? null : AssetIdOf(s_Controller), s_Use.Chooser.Id, s_Seconds, s_Use.Views, s_Use.Layers,
                        s_Action, s_Attachment, s_Stance, s_Sequences, s_Additive && s_Use.AddedIn != null ? AssetIdOf(s_Use.AddedIn) : null));
                }

                m_CycleBlend ??= BlendInto(s_NodeSequences, s_Choices, s_Clips.Where(p_Clip => p_Clip.Action == "cycle" && p_Clip.Views.Contains("thirdPerson")));

                // Between the start and the release of a throw, the first-person fire clip plays while the trigger is held.
                if (s_Clips.Any(p_Clip => p_Clip.Action == "throwStart" && p_Clip.Views.Contains("firstPerson")))
                    s_Clips = s_Clips.Select(p_Clip => p_Clip.Action == "fire" ? p_Clip with { Action = "throwHold" } : p_Clip).ToList();

                return new AnimationWeapon(p_Weapon.Id, p_AssetId, s_Weapon.Value, s_Class?.Value, s_Clips);
            }

            /// <summary>
            /// Whether a clip controller is a motion of the soldier that the chooser of a weapon class adds to the pose of the
            /// weapon. A single pose is none, except the one that lowers the weapon. Only the static bank stays loaded, so a weapon
            /// can replace only its controllers.
            /// </summary>
            private bool IsMovement(Record p_Controller, Record? p_Class) =>
                p_Class?.Object is ant.IndexChooserControllerAsset { IndexAsset.IsNullRef: false } && p_Controller.Object is ant.ClipControllerAsset s_Clip
                && s_Clip.InstanceId.IsStaticReference && (s_Clip.NumTicks * s_Clip.FPSScale > 1 || WeaponActions.IsMovementPose(s_Clip.ObjectName))
                && Single(s_Clip.Anim)?.Object is ant.AnimationAsset { Additive: true }
                && WeaponActions.Movement(p_Class.Object.ObjectName, s_Clip.ObjectName) != null;

            private Dictionary<uint, int> Choices(AnimationWeapon p_Weapon) => Choices((ant.WeaponAsset)RecordOf(p_Weapon.Node).Object);

            /// <summary>The value of each game state that the weapon sets.</summary>
            private Dictionary<uint, int> Choices(ant.WeaponAsset p_Weapon)
            {
                var s_Choices = new Dictionary<uint, int>();

                foreach (var s_Value in new[] { EnumeratorValue(p_Weapon.WeaponEnum), EnumeratorValue(p_Weapon.WeaponClassEnum) })
                {
                    if (s_Value is { } s_Enumerator)
                        s_Choices[s_Enumerator.GameState] = s_Enumerator.Value;
                }

                return s_Choices;
            }

            /// <summary>
            /// Whether the weapon's game state values decide what a chooser plays. The branch is null when the chooser has none
            /// for the value.
            /// </summary>
            private bool TryChoose(ant.IndexChooserControllerAsset p_Chooser, Dictionary<uint, int> p_Choices, out Record? p_Branch)
            {
                p_Branch = null;

                if (p_Chooser.IndexAsset.IsNullRef || !p_Choices.TryGetValue(p_Chooser.IndexAsset.ReferenceId.ReferenceIndex, out var s_Value))
                    return false;

                if (s_Value >= 0 && s_Value < p_Chooser.ChoiceAssetList.Count)
                    p_Branch = Single(p_Chooser.ChoiceAssetList[s_Value]);

                return true;
            }

            /// <summary>Whether a record is a layers controller that adds the controller to the layers below it.</summary>
            private bool Adds(Record p_Layers, Record p_Controller)
            {
                if (p_Layers.Object is not ant.LayersControllerAsset s_Layers)
                    return false;

                for (var i = 0; i < s_Layers.ControllerAssets.Count && i < s_Layers.BlendModes.Count; ++i)
                {
                    if (s_Layers.BlendModes[i] == c_AdditiveBlend && Single(s_Layers.ControllerAssets[i]) == p_Controller)
                        return true;
                }

                return false;
            }

            /// <summary>
            /// Whether a state flow node or transition can pass with the weapon's game state values. A condition passes when
            /// its bool reads as required, and an enumerator pair reads true when its game state holds the enumerator's
            /// value (EnumerationEnumeratorPair::ReadBool). Conditions on other game states are assumed to pass.
            /// </summary>
            private bool Enterable(AntObject p_Object, Dictionary<uint, int> p_Choices) => p_Object switch
            {
                ant.StateFlowNodeControllerAsset s_Node => Passes(s_Node.EntryConditionsRequiredTrue, true, p_Choices)
                                                           && Passes(s_Node.EntryConditionsRequiredFalse, false, p_Choices),
                ant.StateFlowTransitionAsset s_Transition => Passes(s_Transition.ConditionsRequiredTrue, true, p_Choices)
                                                             && Passes(s_Transition.ConditionsRequiredFalse, false, p_Choices),
                _ => true,
            };

            /// <summary>
            /// The transitions of a state flow node that an earlier transition always comes before. The engine takes the first
            /// open one (StateFlowNodeController::GetTicksRemainingToBranch), so a transition never runs when an earlier one
            /// without a branch window needs only conditions that it needs as well. The defibrillator has such a transition
            /// before the one of the throw motions.
            /// </summary>
            private HashSet<Record> NeverTaken(ant.StateFlowNodeControllerAsset p_Node, Dictionary<uint, int> p_Choices)
            {
                var s_NeverTaken = new HashSet<Record>();
                var s_Earlier = new List<HashSet<(Record?, bool)>>();

                foreach (var s_Reference in p_Node.Transitions)
                {
                    if (Single(s_Reference) is not { Object: ant.StateFlowTransitionAsset s_Transition } s_Record || !Enterable(s_Transition, p_Choices)
                        || Single(s_Transition.To)?.Object is not ant.StateFlowNodeControllerAsset s_To || !Enterable(s_To, p_Choices))
                        continue;

                    var s_Conditions = Undecided(s_Transition.ConditionsRequiredTrue, true, p_Choices)
                        .Concat(Undecided(s_Transition.ConditionsRequiredFalse, false, p_Choices))
                        .Concat(Undecided(s_To.EntryConditionsRequiredTrue, true, p_Choices))
                        .Concat(Undecided(s_To.EntryConditionsRequiredFalse, false, p_Choices)).ToHashSet();

                    if (s_Earlier.Any(p_Conditions => p_Conditions.IsSubsetOf(s_Conditions)))
                        s_NeverTaken.Add(s_Record);
                    else if (s_Transition.BranchWindowTypeAsset.IsNullRef && !s_To.IsConduit && Single(s_To.SubjectController)?.Object is not ant.StateFlowControllerAsset)
                        s_Earlier.Add(s_Conditions);
                }

                return s_NeverTaken;
            }

            /// <summary>
            /// Whether a context database can select an entry with the weapon's game state values. A field of the bitmap
            /// type holds one bit for each value of its game state. Other fields are not evaluated.
            /// </summary>
            private static bool Selectable(ant.ContextDatabaseAsset p_Database, ant.EntryAsset p_Entry, Dictionary<uint, int> p_Choices)
            {
                const int c_Bitmap = 2;

                foreach (var (s_Field, s_Cell) in p_Database.FieldDescriptionAssets.Zip(p_Entry.Cells))
                {
                    if (s_Field is ant.FieldDescriptionAsset { FieldType: c_Bitmap, IsMetadata: false, AutoShiftEnumsForBitmap: true } s_Description
                        && !s_Description.GameStateDriverAsset0.IsNullRef
                        && p_Choices.TryGetValue(s_Description.GameStateDriverAsset0.ReferenceId.ReferenceIndex, out var s_Value)
                        && s_Cell is ant.CellAsset s_Bits && (s_Bits.Int0 >> s_Value & 1) == 0)
                        return false;
                }

                return true;
            }

            private bool Passes(IdRefArray<ant.BoolAsset> p_Conditions, bool p_Required, Dictionary<uint, int> p_Choices)
            {
                foreach (var s_Condition in p_Conditions)
                {
                    if (Read(Single(s_Condition), p_Choices) is { } s_Value && s_Value != p_Required)
                        return false;
                }

                return true;
            }

            /// <summary>The conditions, each with the value it needs, that the weapon's game state values do not decide.</summary>
            private IEnumerable<(Record? Condition, bool Required)> Undecided(IdRefArray<ant.BoolAsset> p_Conditions, bool p_Required, Dictionary<uint, int> p_Choices) =>
                p_Conditions.Select(p_Condition => Single(p_Condition)).Where(p_Condition => Read(p_Condition, p_Choices) == null).Select(p_Condition => (p_Condition, p_Required));

            /// <summary>What a condition reads with the weapon's values, or null when they do not decide it.</summary>
            private bool? Read(Record? p_Condition, Dictionary<uint, int> p_Choices)
            {
                if (p_Condition != null && m_NeverSet.Contains(p_Condition.Object.ObjectName))
                    return false;

                return p_Condition?.Object is ant.EnumerationEnumeratorPair s_Pair && EnumeratorValue(s_Pair) is { } s_Enumerator
                    && p_Choices.TryGetValue(s_Enumerator.GameState, out var s_Value) ? s_Value == s_Enumerator.Value : null;
            }

            /// <summary>
            /// Whether the weapon of a partition can have one of the fire types, which decide the signal that it sets when it
            /// fires (AnimatedSoldierWeapon). True for a partition without a weapon.
            /// </summary>
            private static bool Sets(DatabasePartitionBase p_Partition, params AnimatedFireEnum[] p_Types)
            {
                var s_Types = p_Partition.Instances.OfType<ISoldierWeaponData>().SelectMany(p_Data => p_Data.WeaponStates).Select(p_State => p_State.AnimatedFireType)
                    .Concat(p_Partition.Instances.OfType<IWeaponAnimatedFireTypeModifier>().Select(p_Modifier => p_Modifier.AnimatedFireType))
                    .Concat(p_Partition.Instances.OfType<IWeaponAnimationConfigurationModifier>().Select(p_Modifier => p_Modifier.AnimatedFireType)).ToList();

                return s_Types.Count == 0 || s_Types.Any(p_Types.Contains);
            }

            /// <summary>The key of an enumerator pair's game state and the value of its enumerator.</summary>
            private (uint GameState, int Value)? EnumeratorValue(IdRef<ant.EnumerationEnumeratorPair> p_Pair) =>
                Single(p_Pair)?.Object is ant.EnumerationEnumeratorPair s_Pair ? EnumeratorValue(s_Pair) : null;

            private (uint GameState, int Value)? EnumeratorValue(ant.EnumerationEnumeratorPair p_Pair)
            {
                if (p_Pair.GameStateEnumeration.IsNullRef || Single(p_Pair.Enumerator)?.Object is not ant.EnumerationValueAsset s_Enumerator)
                    return null;

                return (p_Pair.GameStateEnumeration.ReferenceId.ReferenceIndex, s_Enumerator.Value);
            }

            /// <summary>The packed id AnimationManager::getAsset resolves to the record, or null when no id provably does.</summary>
            private static int? AssetIdOf(Record p_Record)
            {
                int? s_Index = (p_Record.Key & c_StaticKeyBit) != 0 ? (int)(p_Record.Key & 0xfffff)
                    : !p_Record.Bank.Static && p_Record.Index < p_Record.Bank.OrdinalLimit ? p_Record.Index
                    : null;

                return s_Index is { } s_Value ? unchecked((int)(((uint)p_Record.Bank.ProjectId << 30) | ((uint)p_Record.Bank.Slot << 20) | (uint)s_Value)) : null;
            }

            /// <summary>
            /// Mounts the game configuration bundle, which holds the animation projects, and the weapon bundle of each
            /// SoldierWeaponBlueprint in the subject. The client registers the Weapons superbundle with every level
            /// (Level::loadLevelResources) and loads Name + "_SoldierWeaponBundle" for a weapon
            /// (ClientSoldierWeapon::updateFirstPersonResourceAvailability). The game loads only the parts for the
            /// weapon state and attachments, so the whole bundle can hold further variants.
            /// </summary>
            private void MountGameBundles(DatabasePartitionBase p_Subject)
            {
                MountBundle(BundleNames.Engine(m_Request.Configuration!), "the game configuration");

                if (!m_Mounter.GetMountedSuperbundles().Contains(c_WeaponsSuperbundle))
                {
                    if (m_Mounter.GetAvailableSuperbundles().Contains(c_WeaponsSuperbundle, StringComparer.OrdinalIgnoreCase))
                        m_Mounter.MountSuperbundle(c_WeaponsSuperbundle, false).Wait();
                    else
                        m_Notes.Add($"The game has no superbundle {c_WeaponsSuperbundle}.");
                }

                foreach (var s_Blueprint in p_Subject.Instances.OfType<ISoldierWeaponBlueprint>())
                    MountBundle(BundleNames.Engine(s_Blueprint.Name + "_SoldierWeaponBundle"), $"SoldierWeaponBlueprint {s_Blueprint.Name}");
            }

            /// <summary>
            /// Mounts the bundle that carries the bank chunk of a listed or AntRef package, when exactly one registered
            /// bundle carries it. A missing chunk in several bundles stays unmounted, since the inspection cannot tell
            /// which of them the game loads. Mounted owners are noted too, so a repeated request reports the same.
            /// </summary>
            private void MountPackageChunks(List<Pending> p_Pending)
            {
                var s_Names = new List<string>();

                foreach (var s_Reference in p_Pending)
                {
                    if (s_Reference.List && s_Reference.Package != null)
                        s_Names.Add(s_Reference.Package);
                    else if (s_Reference.AssetId is { } s_Id && Unpack(s_Id) is { } s_Parts && SlotPackage(s_Parts.ProjectId, s_Parts.Slot) is { } s_Package)
                        s_Names.Add(s_Package.Name);
                }

                foreach (var s_Name in s_Names.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    var s_Location = AntBankFile.Locate(m_Mounter, s_Name.ToLowerInvariant());

                    var s_FromResource = s_Location.Source?.StartsWith("resource:", StringComparison.Ordinal) == true;

                    if (s_FromResource || s_Location.Partition == null || s_Location.StreamingGuid == GUID.Empty)
                        continue;

                    var s_Chunk = $"chunk {s_Location.StreamingGuid:D} of package {s_Name}";
                    var s_Owners = m_Mounter.GetAvailableBundles()
                        .Where(p_Bundle => m_Mounter.GetChunksInBundle(p_Bundle).Contains(s_Location.StreamingGuid))
                        .OrderBy(p_Bundle => p_Bundle, StringComparer.Ordinal)
                        .ToList();

                    if (s_Owners.Count == 1)
                        MountBundle(s_Owners[0], s_Chunk);
                    else if (s_Owners.Count > 1)
                        m_Notes.Add($"Bundles {string.Join(", ", s_Owners)} all carry {s_Chunk}. Only those already mounted are used.");
                    else if (s_Location.Blob == null)
                        m_Notes.Add($"No registered bundle carries {s_Chunk}.");
                }
            }

            private void MountBundle(string p_Bundle, string p_Reason)
            {
                if (!m_Mounter.GetMountedBundles().Contains(p_Bundle))
                {
                    if (!m_Mounter.GetAvailableBundles().Contains(p_Bundle))
                    {
                        m_Notes.Add($"Bundle {p_Bundle} for {p_Reason} is in no registered superbundle and is not mounted.");
                        return;
                    }

                    m_Mounter.MountBundle(p_Bundle).Wait();
                }

                m_Notes.Add($"Bundle {p_Bundle} for {p_Reason} is mounted.");
            }

            private void ReadProjects(ILevelData p_Level)
            {
                // AnimationManager stores each project at its ProjectId, so a later project with the same id replaces an earlier one.
                var s_Found = new List<(IAntProjectAsset Project, string Partition)>();

                foreach (var s_Ref in p_Level.AntProjectAssets)
                {
                    if (Instance((CtrRefBase)s_Ref) is IAntProjectAsset s_Project)
                        s_Found.Add((s_Project, m_Partitions[s_Ref.PartitionGuid]!.Name));
                    else
                        m_Notes.Add($"LevelData names project {s_Ref}, which is not mounted.");
                }

                for (var i = 0; i < s_Found.Count; ++i)
                {
                    var (s_Project, s_Partition) = s_Found[i];
                    var s_Active = !s_Found.Skip(i + 1).Any(p_Later => p_Later.Project.ProjectId == s_Project.ProjectId);

                    if (s_Active)
                        m_ActiveProjects[s_Project.ProjectId] = s_Project;

                    m_Projects.Add(new AnimationProject(s_Project.ProjectId, s_Partition, s_Project.Name, s_Project.SceneOp.AssetId,
                        s_Project.PackageAssets.Count, s_Active));
                }
            }

            private List<Pending> FindReferences(DatabasePartitionBase p_Subject)
            {
                var s_Owners = new Dictionary<DataContainerId, List<AnimationOwner>>();

                foreach (var s_Instance in p_Subject.Instances)
                {
                    Walk(s_Instance, "", (p_Path, p_Value, _) =>
                    {
                        if (p_Value is CtrRefBase s_Ref && !s_Ref.IsNull() && s_Ref.PartitionGuid == p_Subject.PartitionGuid)
                        {
                            if (!s_Owners.TryGetValue(s_Ref.InstanceId, out var s_List))
                                s_Owners[s_Ref.InstanceId] = s_List = new List<AnimationOwner>();

                            s_List.Add(new AnimationOwner(s_Instance.InstanceId.ToString(), s_Instance.GetType().Name, p_Path));
                        }
                    });
                }

                var s_Pending = new List<Pending>();

                foreach (var s_Instance in p_Subject.Instances)
                {
                    var s_Id = s_Instance.InstanceId.ToString();
                    var s_Type = s_Instance.GetType().Name;
                    var s_InstanceOwners = s_Owners.GetValueOrDefault(s_Instance.InstanceId) ?? new List<AnimationOwner>();

                    if (s_Instance is IAntPackageAsset s_Self)
                        s_Pending.Add(new Pending { Instance = s_Id, InstanceType = s_Type, Kind = "package", Package = s_Self.Name, List = true, Owners = s_InstanceOwners });

                    Walk(s_Instance, "", (p_Path, p_Value, p_Declared) =>
                    {
                        switch (p_Value)
                        {
                            case IAntRef s_AntRef:
                                s_Pending.Add(new Pending
                                {
                                    Instance = s_Id, InstanceType = s_Type, Path = p_Path, AssetId = s_AntRef.AssetId, Owners = s_InstanceOwners,
                                    Kind = s_Instance is IAntEnumeration ? "antEnumeration" : "antRef",
                                    EnumerationValue = (s_Instance as IAntEnumeration)?.Value,
                                });
                                break;

                            case CtrRefBase s_Ref when typeof(IAntEnumeration).IsAssignableFrom(Target(p_Declared)):
                                if (s_Ref.IsNull())
                                {
                                    s_Pending.Add(new Pending { Instance = s_Id, InstanceType = s_Type, Path = p_Path, Kind = "noEnumeration", Owners = s_InstanceOwners });
                                }
                                else if (s_Ref.PartitionGuid != p_Subject.PartitionGuid && Instance(s_Ref) is IAntEnumeration s_Enumeration)
                                {
                                    // An enumeration in the subject is reported with its own instance and owners.
                                    s_Pending.Add(new Pending
                                    {
                                        Instance = ((DataContainerBase)s_Enumeration).InstanceId.ToString(), InstanceType = s_Enumeration.GetType().Name, Path = "AntAsset",
                                        Kind = "antEnumeration", AssetId = s_Enumeration.AntAsset.AssetId, EnumerationValue = s_Enumeration.Value,
                                        Owners = new List<AnimationOwner> { new(s_Id, s_Type, p_Path) },
                                    });
                                }
                                break;

                            case CtrRefBase s_Ref when !s_Ref.IsNull() && typeof(IAntPackageAsset).IsAssignableFrom(Target(p_Declared)):
                                if (Instance(s_Ref) is IAntPackageAsset s_Package)
                                {
                                    s_Pending.Add(new Pending
                                    {
                                        Instance = s_Id, InstanceType = s_Type, Path = p_Path, Kind = "package", Package = s_Package.Name, List = true, Owners = s_InstanceOwners,
                                    });
                                }
                                else
                                    m_Notes.Add($"{s_Type} {s_Id} {p_Path} names package {s_Ref}, which is not mounted.");
                                break;
                        }
                    });
                }

                // Bundle packages load with the bundle that carries them, with no reference from the subject. The weapons can be
                // in the bundle of the level and the soldier's own motions in the bundle of the game mode.
                var s_Prefix = new AnimationBankCodec().PackagePrefix;
                var s_LevelFolder = BundleNames.Engine(m_Request.Level[..(m_Request.Level.LastIndexOf('/') + 1)]);

                foreach (var s_Bundle in m_Mounter.GetMountedBundles())
                {
                    var s_Partitions = m_Mounter.GetPartitionsInBundle(s_Bundle).ToList();

                    if (!s_Bundle.StartsWith(s_LevelFolder, StringComparison.OrdinalIgnoreCase)
                        && !s_Partitions.Contains(m_Request.Subject, StringComparer.OrdinalIgnoreCase))
                        continue;

                    foreach (var s_Name in s_Partitions.Where(p_Name => p_Name.StartsWith(s_Prefix, StringComparison.OrdinalIgnoreCase)))
                    {
                        if (LoadPartition(s_Name)?.Instances.OfType<IAntPackageAsset>().FirstOrDefault() is { } s_Package)
                            s_Pending.Add(new Pending { Instance = s_Bundle, InstanceType = "bundle", Path = s_Name, Kind = "bundlePackage", Package = s_Package.Name });
                    }
                }

                foreach (var s_Name in m_Request.Packages ?? new List<string>())
                    s_Pending.Add(new Pending { InstanceType = "request", Path = s_Name, Kind = "package", Package = s_Name, List = true });

                return s_Pending;
            }

            private AnimationReference Resolve(Pending p_Reference, int? p_ProjectId, int? p_Slot)
            {
                AnimationResolution s_Resolution;
                int? s_Index = null;
                string? s_Enumerator = null;

                if (p_Reference.Package != null)
                {
                    var s_Reason = p_Reference.List ? null : $"In bundle {p_Reference.Instance}. Loaded for key lookups, not listed.";

                    s_Resolution = p_Slot is { } s_PackageSlot
                        ? GetBank(p_ProjectId!.Value, s_PackageSlot) is { Assets: not null }
                            ? new AnimationResolution("resolved", null, s_Reason, new List<string>())
                            : Unresolved(BankError(GetBank(p_ProjectId.Value, s_PackageSlot)))
                        : Unresolved($"No slot of an active project names package '{p_Reference.Package}'.");
                }
                else if (p_Reference.AssetId is { } s_AssetId)
                {
                    s_Resolution = ResolveAssetId(s_AssetId);

                    if (Unpack(s_AssetId) is { } s_Parts)
                    {
                        p_ProjectId = s_Parts.ProjectId;
                        p_Slot = s_Parts.Slot;
                        s_Index = s_Parts.Index;
                    }

                    foreach (var s_Target in s_Resolution.Nodes.Select(RecordOf))
                        Expand(s_Target, m_Request.Depth, 1);

                    if (p_Reference.EnumerationValue is { } s_Value && s_Resolution.Nodes.Count == 1)
                        s_Enumerator = Enumerator(RecordOf(s_Resolution.Nodes[0]), s_Value)?.Object.ObjectName;
                }
                else
                {
                    s_Resolution = new AnimationResolution("null", null, "The field holds no enumeration.", new List<string>());
                }

                return new AnimationReference(p_Reference.Instance, p_Reference.InstanceType, p_Reference.Path, p_Reference.Kind, p_Reference.AssetId,
                    p_ProjectId, p_Slot, s_Index, p_Reference.EnumerationValue, s_Enumerator, p_Reference.Package, p_Reference.Owners, s_Resolution);
            }

            /// <summary>AnimationManager::getAsset.</summary>
            private AnimationResolution ResolveAssetId(int p_AssetId)
            {
                if (p_AssetId == c_NullAssetId)
                    return new AnimationResolution("null", null, null, new List<string>());

                if (p_AssetId == c_ReservedAssetId)
                    return new AnimationResolution("reserved", null, "-2 is reserved and has no project.", new List<string>());

                var (s_ProjectId, s_Slot, s_Index) = Unpack(p_AssetId)!.Value;

                if (!m_ActiveProjects.TryGetValue(s_ProjectId, out var s_Project))
                    return Unresolved($"The level configures no project {s_ProjectId}.");

                if (s_Slot >= s_Project.PackageAssets.Count)
                    return Unresolved($"Project {s_ProjectId} has {s_Project.PackageAssets.Count} package slots, not slot {s_Slot}.");

                if (SlotPackage(s_ProjectId, s_Slot) == null)
                    return Unresolved($"Project {s_ProjectId} slot {s_Slot} is empty.");

                var s_Bank = GetBank(s_ProjectId, s_Slot);

                if (s_Bank.Assets == null)
                    return Unresolved(BankError(s_Bank));

                if (!s_Bank.Static && s_Index < s_Bank.Records.Count)
                {
                    if (s_Index >= s_Bank.OrdinalLimit)
                    {
                        return Unresolved($"Ordinal {s_Index} of {s_Bank.Package.Name} is not provable: record {s_Bank.OrdinalLimit} has a static-bit key, "
                                          + "which the engine skips when that key is already registered.");
                    }

                    return new AnimationResolution("predicted", "ordinal",
                        "Stream index, assuming every earlier record created and registered. Factory and creation failures cannot be checked offline.",
                        new List<string> { s_Bank.Records[s_Index].Id });
                }

                return ResolveKey((uint)s_Index);
            }

            /// <summary>AssetResolver::GetAsset over the banks this inspection loaded.</summary>
            private AnimationResolution ResolveKey(uint p_Key) => Resolution(p_Key, m_ByKey.GetValueOrDefault(p_Key) ?? new List<Record>());

            private static AnimationResolution Resolution(uint p_Key, List<Record> p_Candidates)
            {
                var s_Via = (p_Key & c_StaticKeyBit) != 0 ? "staticKey" : "bundleKey";

                if (p_Candidates.Count == 0)
                    return new AnimationResolution("unresolved", s_Via, $"No loaded bank registers key {p_Key:X8}.", new List<string>());

                var s_Ids = p_Candidates.Select(p_Record => p_Record.Id).ToList();

                if (p_Candidates.Count > 1)
                {
                    var s_Wins = s_Via == "staticKey" ? "the first" : "the last";
                    return new AnimationResolution("ambiguous", s_Via, $"{p_Candidates.Count} loaded records have key {p_Key:X8}; {s_Wins} registered at runtime wins.", s_Ids);
                }

                return new AnimationResolution("resolved", s_Via, null, s_Ids);
            }

            private static AnimationResolution Unresolved(string p_Reason) => new("unresolved", null, p_Reason, new List<string>());

            private static (int ProjectId, int Slot, int Index)? Unpack(int p_AssetId)
            {
                if (p_AssetId == c_NullAssetId || p_AssetId == c_ReservedAssetId)
                    return null;

                var s_Word = unchecked((uint)p_AssetId);
                return ((int)(s_Word >> 30), (int)((s_Word >> 20) & 0x3ff), (int)(s_Word & 0xfffff));
            }

            /// <summary>The EnumerationValueAsset a GameStateEnumerationAsset names for a value.</summary>
            private Record? Enumerator(Record p_GameState, int p_Value)
            {
                if (p_GameState.Object is not ant.GameStateEnumerationAsset s_GameState || Single(s_GameState.EnumerationAsset)?.Object is not ant.EnumerationAsset s_Enumeration)
                    return null;

                return s_Enumeration.EnumerationValues
                    .Select(Single)
                    .FirstOrDefault(p_Record => (p_Record?.Object as ant.EnumerationValueAsset)?.Value == p_Value);
            }

            private Record? Single(IdRefBase p_Ref) =>
                !p_Ref.IsNullRef && m_ByKey.TryGetValue(p_Ref.ReferenceId.ReferenceIndex, out var s_List) && s_List.Count == 1 ? s_List[0] : null;

            private Record RecordOf(string p_Id) => m_ById[p_Id];

            private List<Record> Targets(Import p_Import) => m_ByKey.GetValueOrDefault(p_Import.Key) ?? new List<Record>();

            private IEnumerable<(int ProjectId, int Slot)> PackageSlots(string p_Name)
            {
                foreach (var s_Project in m_ActiveProjects)
                {
                    for (var s_Slot = 0; s_Slot < s_Project.Value.PackageAssets.Count; ++s_Slot)
                    {
                        if (string.Equals(SlotPackage(s_Project.Key, s_Slot)?.Name, p_Name, StringComparison.OrdinalIgnoreCase))
                            yield return (s_Project.Key, s_Slot);
                    }
                }
            }

            private IAntPackageAsset? SlotPackage(int p_ProjectId, int p_Slot)
            {
                if (!m_ActiveProjects.TryGetValue(p_ProjectId, out var s_Project) || p_Slot >= s_Project.PackageAssets.Count)
                    return null;

                if (!m_Slots.TryGetValue((p_ProjectId, p_Slot), out var s_Package))
                {
                    var s_Ref = s_Project.PackageAssets[p_Slot];
                    s_Package = s_Ref.IsNull() ? null : Instance((CtrRefBase)s_Ref) as IAntPackageAsset;
                    m_Slots[(p_ProjectId, p_Slot)] = s_Package;
                }

                return s_Package;
            }

            /// <summary>
            /// The bank of a package slot. The engine finds a loaded bank by package name, so two slots with the same
            /// name share one blob.
            /// </summary>
            private Bank GetBank(int p_ProjectId, int p_Slot)
            {
                if (m_Banks.TryGetValue((p_ProjectId, p_Slot), out var s_Bank))
                    return s_Bank;

                var s_Package = SlotPackage(p_ProjectId, p_Slot)!;

                if (!m_Blobs.TryGetValue(s_Package.Name, out var s_Blob))
                {
                    var s_Location = AntBankFile.Locate(m_Mounter, s_Package.Name.ToLowerInvariant());
                    LoadedBank? s_Loaded = null;
                    var s_Error = s_Location.Error;

                    if (s_Location.Blob != null)
                    {
                        try
                        {
                            s_Loaded = LoadBank(s_Location.Blob);
                        }
                        catch (Exception s_Ex)
                        {
                            s_Error = $"The bank does not load: {s_Ex.GetType().Name}: {s_Ex.Message}";
                        }
                    }

                    s_Blob = (s_Location, s_Loaded, s_Error);
                    m_Blobs[s_Package.Name] = s_Blob;
                }

                var s_Static = s_Blob.Location.Blob is { } s_Stored && PackageKind(s_Stored) == AntPackagingType.AntPackagingType_Static;
                var s_Objects = s_Blob.Bank?.Assets.Objects ?? new List<AntObject>();
                var s_StaticKeyed = s_Objects.FindIndex(p_Object => (p_Object.InstanceId.ReferenceIndex & c_StaticKeyBit) != 0);

                s_Bank = new Bank
                {
                    ProjectId = p_ProjectId, Slot = p_Slot, Package = s_Package, Location = s_Blob.Location, Assets = s_Blob.Bank?.Assets,
                    Error = s_Blob.Error, Static = s_Static, OrdinalLimit = s_StaticKeyed < 0 ? s_Objects.Count : s_StaticKeyed,
                };

                for (var i = 0; i < s_Objects.Count; ++i)
                    s_Bank.Records.Add(new Record { Bank = s_Bank, Index = i, Object = s_Objects[i], Imports = s_Blob.Bank!.Imports[i] });

                m_Banks[(p_ProjectId, p_Slot)] = s_Bank;
                IndexBank(s_Bank);

                return s_Bank;
            }

            private LoadedBank LoadBank(IObjectVariant p_Blob)
            {
                var s_Hash = Convert.ToHexString(p_Blob.GetCompressedHash()?.Hash ?? SHA256.HashData(p_Blob.ReadAll()));

                if (!m_LoadedBanks.TryGetValue(s_Hash, out var s_Bank) && !s_LastBanks.TryGetValue(s_Hash, out s_Bank))
                {
                    var s_Assets = AntBankFile.Load(p_Blob.ReadAll());
                    s_Bank = new LoadedBank(s_Assets, s_Assets.Objects.Select(p_Object => Imports(p_Object, "").ToList()).ToList());
                }

                m_LoadedBanks[s_Hash] = s_Bank;
                return s_Bank;
            }

            /// <summary>The package word at the start of the blob, which the loader also accepts byte-swapped.</summary>
            private static AntPackagingType PackageKind(IObjectVariant p_Blob)
            {
                using var s_Reader = p_Blob.GetReader();
                var s_Word = BinaryPrimitives.ReadUInt32BigEndian(s_Reader.ReadBytes(4));

                if (s_Word > (uint)AntPackagingType.AntPackagingType_AnimationSet)
                    s_Word = BinaryPrimitives.ReverseEndianness(s_Word);

                return (AntPackagingType)s_Word;
            }

            private static string BankError(Bank p_Bank) => p_Bank.Location.Partition == null
                ? $"Package partition '{p_Bank.Package.Name}' is not mounted. {p_Bank.Error}"
                : $"The bank of '{p_Bank.Package.Name}' is not available: {p_Bank.Error}";

            /// <summary>Indexes a bank when it loads, so banks found by a later ordinal resolution are indexed too.</summary>
            private void IndexBank(Bank p_Bank)
            {
                // The same blob can sit in two slots; index each loaded record once per slot it is reachable from.
                foreach (var s_Record in p_Bank.Records)
                {
                    if (!m_ByKey.TryGetValue(s_Record.Key, out var s_Records))
                        m_ByKey[s_Record.Key] = s_Records = new List<Record>();

                    s_Records.Add(s_Record);
                    m_ById[s_Record.Id] = s_Record;

                    foreach (var s_Import in s_Record.Imports)
                    {
                        if (!m_Users.TryGetValue(s_Import.Key, out var s_Users))
                            m_Users[s_Import.Key] = s_Users = new List<(Record, Import)>();

                        s_Users.Add((s_Record, s_Import));
                    }
                }
            }

            private void Expand(Record p_Record, int p_Down, int p_Up)
            {
                if (m_Expanded.TryGetValue(p_Record, out var s_Seen) && s_Seen.Down >= p_Down && s_Seen.Up >= p_Up)
                    return;

                m_Expanded[p_Record] = (Math.Max(p_Down, s_Seen.Down), Math.Max(p_Up, s_Seen.Up));

                if (p_Down > 0)
                {
                    foreach (var s_Import in p_Record.Imports)
                    {
                        foreach (var s_Target in Targets(s_Import))
                            Expand(s_Target, p_Down - 1, 0);
                    }
                }

                if (p_Up > 0)
                {
                    foreach (var (s_User, _) in m_Users.GetValueOrDefault(p_Record.Key) ?? new List<(Record, Import)>())
                        Expand(s_User, 0, p_Up - 1);
                }
            }

            private AnimationNode Node(Record p_Record)
            {
                var s_Refs = new List<AnimationLink>();

                foreach (var s_Import in p_Record.Imports)
                {
                    var s_Targets = Targets(s_Import);
                    var s_Resolution = Resolution(s_Import.Key, s_Targets);
                    var s_Target = s_Targets.Count == 1 ? s_Targets[0].Object : null;
                    s_Refs.Add(new AnimationLink(s_Import.Field, Hex(s_Import.Ref.ReferenceId), s_Import.Expects, s_Target?.GetType().Name,
                        s_Target?.ObjectName, s_Resolution));
                }

                var s_AllUsers = m_Users.GetValueOrDefault(p_Record.Key) ?? new List<(Record, Import)>();
                var s_Users = new List<AnimationLink>();

                // Users are listed where the inspection followed them; elsewhere only their number.
                foreach (var (s_User, s_Import) in m_Expanded[p_Record].Up > 0 ? s_AllUsers : new List<(Record, Import)>())
                {
                    s_Users.Add(new AnimationLink(s_Import.Field, Hex(s_Import.Ref.ReferenceId), s_Import.Expects, s_User.Object.GetType().Name,
                        s_User.Object.ObjectName, new AnimationResolution("resolved", null, null, new List<string> { s_User.Id })));
                }

                return new AnimationNode(p_Record.Bank.ProjectId, p_Record.Bank.Slot, p_Record.Bank.Package.Name, p_Record.Index,
                    Hex(p_Record.Object.InstanceId), p_Record.Object.GetType().Name, p_Record.Object.ObjectName, Clip(p_Record.Object), s_Refs, s_AllUsers.Count, s_Users);
            }

            private static AnimationClip? Clip(AntObject p_Object)
            {
                if (p_Object is not ant.AnimationAsset s_Animation)
                    return null;

                var s_Codec = System.Text.Encoding.ASCII.GetString(BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(s_Animation.CodecType))).TrimEnd();
                var s_Cycle = p_Object is ant.VbrAnimationAsset s_VbrClip
                    ? ((VbrFlags)s_VbrClip.Flags).HasFlag(VbrFlags.Cycle)
                    : p_Object.GetType().GetProperty("Cycle")?.GetValue(p_Object) as bool?;
                string s_Payload;
                string? s_Detail = null;
                int? s_Frames = null;

                try
                {
                    s_Frames = ClipSampler.Keys(s_Animation).KeyTimes.Length;
                    s_Payload = "decoded";
                }
                catch (Exception s_Ex)
                {
                    s_Payload = "failed";
                    s_Detail = $"{s_Ex.GetType().Name}: {s_Ex.Message}";
                }

                return new AnimationClip(s_Codec, s_Animation.AnimId, s_Animation.EndFrame, s_Animation.TrimOffset, s_Animation.Additive, s_Cycle,
                    s_Payload, s_Detail, s_Frames);
            }

            private AnimationPackage Package(Bank p_Bank)
            {
                string? s_Note;

                if (p_Bank.Assets == null)
                    s_Note = null;
                else if (p_Bank.Static)
                    s_Note = "Static bank: no ordinal vector, packed indices are looked up as keys.";
                else if (p_Bank.OrdinalLimit < p_Bank.Records.Count)
                    s_Note = $"Record {p_Bank.OrdinalLimit} has a static-bit key; ordinals from there on are not provable.";
                else
                    s_Note = "Ordinals are stream indices if every record created and registered.";

                return new AnimationPackage(p_Bank.ProjectId, p_Bank.Slot, p_Bank.Package.Name, p_Bank.Package.PackagingType.ToString(),
                    p_Bank.Location.Partition != null, p_Bank.Location.Blob == null ? null : p_Bank.Location.Source, p_Bank.Assets != null,
                    p_Bank.Assets == null ? BankError(p_Bank) : null, p_Bank.Static, p_Bank.Records.Count,
                    p_Bank.Assets == null || p_Bank.Static ? null : p_Bank.OrdinalLimit, s_Note,
                    p_Bank.ListContents ? p_Bank.Records.Select(p_Record => p_Record.Id).ToList() : new List<string>());
            }

            /// <summary>Every non-null key reference a record holds, in its fields, owned objects and lists.</summary>
            private IEnumerable<Import> Imports(object p_Value, string p_Prefix)
            {
                foreach (var s_Property in Properties(p_Value.GetType(), typeof(AntObject)))
                {
                    var s_Name = p_Prefix + s_Property.Name;

                    switch (s_Property.GetValue(p_Value))
                    {
                        case IdRefBase s_Ref:
                            if (!s_Ref.IsNullRef)
                                yield return new Import(s_Name, s_Ref);
                            break;

                        case AntObject s_Owned:
                            foreach (var s_Import in Imports(s_Owned, s_Name + "."))
                                yield return s_Import;
                            break;

                        case IList s_List when s_List.Count > 0 && s_List[0] is IdRefBase or AntObject:
                            for (var i = 0; i < s_List.Count; ++i)
                            {
                                if (s_List[i] is IdRefBase s_ItemRef && !s_ItemRef.IsNullRef)
                                    yield return new Import($"{s_Name}[{i}]", s_ItemRef);
                                else if (s_List[i] is AntObject s_Item)
                                    foreach (var s_Import in Imports(s_Item, $"{s_Name}[{i}]."))
                                        yield return s_Import;
                            }
                            break;
                    }
                }
            }

            /// <summary>Visits every AntRef and CtrRef an EBX instance holds, in its fields, structs and arrays, with the declared type.</summary>
            private void Walk(object p_Value, string p_Path, Action<string, object, Type> p_Visit)
            {
                foreach (var s_Property in Properties(p_Value.GetType(), typeof(DataContainerBase)))
                {
                    var s_Path = p_Path.Length == 0 ? s_Property.Name : p_Path + "." + s_Property.Name;

                    if (s_Property.GetValue(p_Value) is { } s_Value)
                        Visit(s_Value, s_Property.PropertyType, s_Path, p_Visit);
                }
            }

            private void Visit(object p_Value, Type p_Declared, string p_Path, Action<string, object, Type> p_Visit)
            {
                switch (p_Value)
                {
                    case IAntRef or CtrRefBase:
                        p_Visit(p_Path, p_Value, p_Declared);
                        break;

                    case IList s_List when ElementType(p_Declared) is { } s_Element && (typeof(CtrRefBase).IsAssignableFrom(s_Element) || typeof(EbxSerializable).IsAssignableFrom(s_Element)):
                        for (var i = 0; i < s_List.Count; ++i)
                        {
                            if (s_List[i] is { } s_Item)
                                Visit(s_Item, s_Element, $"{p_Path}[{i}]", p_Visit);
                        }
                        break;

                    case EbxSerializable s_Struct and not DataContainerBase:
                        Walk(s_Struct, p_Path, p_Visit);
                        break;
                }
            }

            private static Type? ElementType(Type p_List) =>
                p_List.GetInterfaces().FirstOrDefault(p_Interface => p_Interface.IsGenericType && p_Interface.GetGenericTypeDefinition() == typeof(IList<>))
                    ?.GetGenericArguments()[0];

            private static Type Target(Type p_RefType) => p_RefType.IsGenericType ? p_RefType.GetGenericArguments()[0] : typeof(DataContainerBase);

            private PropertyInfo[] Properties(Type p_Type, Type p_Skip)
            {
                if (!m_Properties.TryGetValue(p_Type, out var s_Properties))
                {
                    s_Properties = p_Type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p_Property => p_Property.GetIndexParameters().Length == 0 && p_Property.DeclaringType != p_Skip && p_Property.CanRead)
                        .ToArray();
                    m_Properties[p_Type] = s_Properties;
                }

                return s_Properties;
            }

            private DatabasePartitionBase? LoadPartition(string p_Name)
            {
                if (!m_Mounter.TryGetPartition(p_Name, out var s_Object) || s_Object.FirstVariant == null)
                    return null;

                var s_Partition = m_Converter.FromPartitionObject(p_Name, s_Object.FirstVariant);
                m_Partitions[s_Partition.PartitionGuid] = s_Partition;
                return s_Partition;
            }

            private DataContainerBase? Instance(CtrRefBase p_Ref)
            {
                if (!m_Partitions.TryGetValue(p_Ref.PartitionGuid, out var s_Partition))
                {
                    s_Partition = m_Mounter.TryGetPartitionByGuid(p_Ref.PartitionGuid, out var s_Name, out var s_Object) && s_Object.FirstVariant != null
                        ? m_Converter.FromPartitionObject(s_Name, s_Object.FirstVariant)
                        : null;
                    m_Partitions[p_Ref.PartitionGuid] = s_Partition;
                }

                return s_Partition?.Instances.FirstOrDefault(p_Instance => p_Instance.InstanceId == p_Ref.InstanceId);
            }

            private static string Hex(AntGuid p_Guid) => Convert.ToHexString(p_Guid.Value);
        }
    }
}
