using System;
using System.Buffers.Binary;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimeLib;
using RimeLib.Animation;
using RimeLib.Animation.EA.Types;
using RimeLib.Animation.Frostbite2_0.EA.Compression.Curve;
using RimeLib.Animation.Frostbite2_0.EA.Compression.DCT;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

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
    public class AnimationInspector : IAnimationInspector
    {
        public EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2_0 };

        public AnimationInspection? Inspect(IEngineMounter p_Mounter, AnimationInspectionRequest p_Request, out string? p_Error) =>
            new Inspection(p_Mounter, p_Request).Run(out p_Error);

        private sealed class Bank
        {
            public int ProjectId { get; init; }
            public int Slot { get; init; }
            public fb.AntPackageAsset Package { get; init; } = null!;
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

            /// <summary>Every non-null key reference the record holds, found once when its bank loads.</summary>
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

            /// <summary>Whether to list the package's records. Packages that only share the subject's bundle are loaded for key lookups.</summary>
            public bool List { get; init; }

            public List<AnimationOwner> Owners { get; init; } = new();
        }

        private sealed class Inspection
        {
            private const uint c_StaticKeyBit = 0x80000;
            private const int c_NullAssetId = -1;
            private const int c_ReservedAssetId = -2;
            private const string c_WeaponsSuperbundle = "win32/weapons";

            // Animatable::getControllerTiming converts controller ticks to seconds at this rate.
            private const float c_TicksPerSecond = 60.0f;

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
            private readonly Dictionary<int, fb.AntProjectAsset> m_ActiveProjects = new();
            private readonly Dictionary<(int, int), fb.AntPackageAsset?> m_Slots = new();
            private readonly Dictionary<(int, int), Bank> m_Banks = new();
            private readonly Dictionary<string, (AntBankFile.Location Location, AssetBank? Assets, string? Error)> m_Blobs =
                new(StringComparer.OrdinalIgnoreCase);

            private readonly Dictionary<uint, List<Record>> m_ByKey = new();
            private readonly Dictionary<string, Record> m_ById = new();
            private readonly Dictionary<uint, List<(Record User, Import Import)>> m_Users = new();
            private readonly Dictionary<Type, PropertyInfo[]> m_Properties = new();
            private readonly Dictionary<Record, (int Down, int Up)> m_Expanded = new();
            private readonly List<string> m_Notes = new();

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
                if (s_Level?.Instances.OfType<fb.LevelData>().FirstOrDefault() is not { } s_LevelData)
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
                        if (SlotPackage(s_Project.Key, s_Slot)?.PackagingType == fb.AntPackagingType.AntPackagingType_Static)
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
                    s_Weapons, m_Notes);
            }

            /// <summary>
            /// The character's view animatables. A component's OnAnimatableCreated event reaches the character entity as
            /// RegisterAnimatableComponent1p or RegisterAnimatableComponent3p (ClientCharacterEntity::onEvent). Server
            /// components are left out. Each actor comes with the record of its root controller.
            /// </summary>
            private List<(AnimationActor Actor, Record? Root)> FindActors(DatabasePartitionBase p_Character)
            {
                var s_Actors = new List<(AnimationActor Actor, Record? Root)>();

                foreach (var s_Connection in p_Character.Instances.OfType<fb.EntityBusData>().SelectMany(p_Bus => p_Bus.EventConnections))
                {
                    if (s_Connection.SourceEvent.Id != c_OnAnimatableCreated)
                        continue;

                    var s_View = c_ViewEvents.FirstOrDefault(p_Event => p_Event.Event == s_Connection.TargetEvent.Id).View;

                    if (s_View == null || Instance(s_Connection.Source) is not fb.AntAnimatableComponentData s_Component || s_Component.Realm == fb.Realm.Realm_Server)
                        continue;

                    var s_Instance = s_Component.InstanceId.ToString();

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
            /// branch, and state flow conditions on the two game states are evaluated with the weapon's values. A weapon
            /// clip is a clip controller reached through the branch of a specific weapon chooser. Conditions on other game
            /// states, which gameplay sets at runtime, are not evaluated.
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

                var s_Choices = new Dictionary<uint, int> { [s_Weapon.GameState] = s_Weapon.Value };

                if (s_Class is { } s_WeaponClass)
                    s_Choices[s_WeaponClass.GameState] = s_WeaponClass.Value;

                var s_Found = new Dictionary<Record, (Record Chooser, List<string> Views, List<AnimationClipLayer> Layers)>();
                var s_Order = new List<Record>();

                foreach (var (s_Actor, s_Root) in p_Actors.Where(p_Actor => p_Actor.Root != null))
                {
                    // Each record is visited once outside and once inside a weapon branch, in each layer of the
                    // outermost layers controller on the path. The chooser and the layer travel along only to name where
                    // a clip was found.
                    var s_Seen = new HashSet<(Record, bool, (Record, int)?)>();
                    var s_Stack = new Stack<(Record Record, Record? Chooser, (Record Layers, int Index)? Layer)>();
                    s_Stack.Push((s_Root!, null, null));

                    while (s_Stack.TryPop(out var s_Item))
                    {
                        var (s_Record, s_Chooser, s_Layer) = s_Item;

                        if (!s_Seen.Add((s_Record, s_Chooser != null, s_Layer)))
                            continue;

                        if (!Enterable(s_Record.Object, s_Choices))
                            continue;

                        if (s_Record.Object is ant.ClipControllerAsset)
                        {
                            if (s_Chooser == null)
                                continue;

                            if (!s_Found.TryGetValue(s_Record, out var s_Use))
                            {
                                s_Found[s_Record] = s_Use = (s_Chooser, new List<string>(), new List<AnimationClipLayer>());
                                s_Order.Add(s_Record);
                            }

                            if (!s_Use.Views.Contains(s_Actor.View))
                                s_Use.Views.Add(s_Actor.View);

                            if (s_Layer is var (s_Layers, s_LayerIndex) && Single(((ant.LayersControllerAsset)s_Layers.Object).ControllerAssets[s_LayerIndex]) is { } s_LayerEntry
                                && !s_Use.Layers.Any(p_Layer => p_Layer.View == s_Actor.View && p_Layer.Layers == s_Layers.Id && p_Layer.Index == s_LayerIndex))
                                s_Use.Layers.Add(new AnimationClipLayer(s_Actor.View, s_Layers.Id, AssetIdOf(s_Layers), s_LayerIndex, s_LayerEntry.Id));

                            continue;
                        }

                        if (s_Layer == null && s_Record.Object is ant.LayersControllerAsset s_Outer)
                        {
                            for (var i = 0; i < s_Outer.ControllerAssets.Count; ++i)
                            {
                                if (Single(s_Outer.ControllerAssets[i]) is { } s_OuterEntry)
                                    s_Stack.Push((s_OuterEntry, s_Chooser, (s_Record, i)));
                            }
                        
                            continue;
                        }

                        if (s_Record.Object is ant.IndexChooserControllerAsset s_Index && !s_Index.IndexAsset.IsNullRef
                            && s_Choices.TryGetValue(s_Index.IndexAsset.ReferenceId.ReferenceIndex, out var s_Value))
                        {
                            var s_Inner = s_Index.IndexAsset.ReferenceId.ReferenceIndex == s_Weapon.GameState ? s_Record : s_Chooser;

                            if (s_Value >= 0 && s_Value < s_Index.ChoiceAssetList.Count && Single(s_Index.ChoiceAssetList[s_Value]) is { } s_Branch)
                                s_Stack.Push((s_Branch, s_Inner, s_Layer));

                            continue;
                        }

                        foreach (var s_Import in s_Record.Imports)
                        {
                            if (Targets(s_Import) is [var s_Target] && s_Target.Object is not ant.AnimationAsset)
                                s_Stack.Push((s_Target, s_Chooser, s_Layer));
                        }
                    }
                }

                foreach (var s_Controller in s_Order)
                {
                    var (s_Chooser, s_Views, s_ClipLayers) = s_Found[s_Controller];

                    Expand(s_Controller, 1, 0);
                    Expand(s_Chooser, 0, 0);

                    foreach (var s_ClipLayer in s_ClipLayers)
                    {
                        Expand(RecordOf(s_ClipLayer.Layers), 0, 0);
                        Expand(RecordOf(s_ClipLayer.Node), 0, 0);
                    }

                    var s_Seconds = ((ant.ClipControllerAsset)s_Controller.Object).NumTicks / c_TicksPerSecond;
                    s_Clips.Add(new AnimationWeaponClip(s_Controller.Id, AssetIdOf(s_Controller), s_Chooser.Id, s_Seconds, s_Views, s_ClipLayers));
                }

                return new AnimationWeapon(p_Weapon.Id, p_AssetId, s_Weapon.Value, s_Class?.Value, s_Clips);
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

            private bool Passes(IdRefArray<ant.BoolAsset> p_Conditions, bool p_Required, Dictionary<uint, int> p_Choices)
            {
                foreach (var s_Condition in p_Conditions)
                {
                    if (Single(s_Condition)?.Object is not ant.EnumerationEnumeratorPair s_Pair || EnumeratorValue(s_Pair) is not { } s_Enumerator
                        || !p_Choices.TryGetValue(s_Enumerator.GameState, out var s_Value))
                        continue;

                    if ((s_Value == s_Enumerator.Value) != p_Required)
                        return false;
                }

                return true;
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

                foreach (var s_Blueprint in p_Subject.Instances.OfType<fb.SoldierWeaponBlueprint>())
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
                    else if (s_Location.Data == null)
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

            private void ReadProjects(fb.LevelData p_Level)
            {
                // AnimationManager stores each project at its ProjectId, so a later project with the same id replaces an earlier one.
                var s_Found = new List<(fb.AntProjectAsset Project, string Partition)>();

                foreach (var s_Ref in p_Level.AntProjectAssets)
                {
                    if (Instance(s_Ref) is fb.AntProjectAsset s_Project)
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

                    if (s_Instance is fb.AntPackageAsset s_Self)
                        s_Pending.Add(new Pending { Instance = s_Id, InstanceType = s_Type, Kind = "package", Package = s_Self.Name, List = true, Owners = s_InstanceOwners });

                    Walk(s_Instance, "", (p_Path, p_Value, p_Declared) =>
                    {
                        switch (p_Value)
                        {
                            case fb.AntRef s_AntRef:
                                s_Pending.Add(new Pending
                                {
                                    Instance = s_Id, InstanceType = s_Type, Path = p_Path, AssetId = s_AntRef.AssetId, Owners = s_InstanceOwners,
                                    Kind = s_Instance is fb.AntEnumeration ? "antEnumeration" : "antRef",
                                    EnumerationValue = (s_Instance as fb.AntEnumeration)?.Value,
                                });
                                break;

                            case CtrRefBase s_Ref when typeof(fb.AntEnumeration).IsAssignableFrom(Target(p_Declared)):
                                if (s_Ref.IsNull())
                                {
                                    s_Pending.Add(new Pending { Instance = s_Id, InstanceType = s_Type, Path = p_Path, Kind = "noEnumeration", Owners = s_InstanceOwners });
                                }
                                else if (s_Ref.PartitionGuid != p_Subject.PartitionGuid && Instance(s_Ref) is fb.AntEnumeration s_Enumeration)
                                {
                                    // An enumeration in the subject is reported with its own instance and owners.
                                    s_Pending.Add(new Pending
                                    {
                                        Instance = s_Enumeration.InstanceId.ToString(), InstanceType = s_Enumeration.GetType().Name, Path = "AntAsset",
                                        Kind = "antEnumeration", AssetId = s_Enumeration.AntAsset.AssetId, EnumerationValue = s_Enumeration.Value,
                                        Owners = new List<AnimationOwner> { new(s_Id, s_Type, p_Path) },
                                    });
                                }
                                break;

                            case CtrRefBase s_Ref when !s_Ref.IsNull() && typeof(fb.AntPackageAsset).IsAssignableFrom(Target(p_Declared)):
                                if (Instance(s_Ref) is fb.AntPackageAsset s_Package)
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

                // Bundle packages load with the bundle that carries them, with no reference from the subject.
                var s_Prefix = new AnimationBankCodec().PackagePrefix;

                foreach (var s_Bundle in m_Mounter.GetMountedBundles())
                {
                    var s_Partitions = m_Mounter.GetPartitionsInBundle(s_Bundle).ToList();

                    if (!s_Partitions.Contains(m_Request.Subject, StringComparer.OrdinalIgnoreCase))
                        continue;

                    foreach (var s_Name in s_Partitions.Where(p_Name => p_Name.StartsWith(s_Prefix, StringComparison.OrdinalIgnoreCase)))
                    {
                        if (LoadPartition(s_Name)?.Instances.OfType<fb.AntPackageAsset>().FirstOrDefault() is { } s_Package)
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
                    var s_Reason = p_Reference.List ? null : $"Shares bundle {p_Reference.Instance} with the subject. Loaded for key lookups, not listed.";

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

            private fb.AntPackageAsset? SlotPackage(int p_ProjectId, int p_Slot)
            {
                if (!m_ActiveProjects.TryGetValue(p_ProjectId, out var s_Project) || p_Slot >= s_Project.PackageAssets.Count)
                    return null;

                if (!m_Slots.TryGetValue((p_ProjectId, p_Slot), out var s_Package))
                {
                    var s_Ref = s_Project.PackageAssets[p_Slot];
                    s_Package = s_Ref.IsNull() ? null : Instance(s_Ref) as fb.AntPackageAsset;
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
                    AssetBank? s_Assets = null;
                    var s_Error = s_Location.Error;

                    if (s_Location.Data != null)
                    {
                        try
                        {
                            s_Assets = AntBankFile.Load(s_Location.Data);
                        }
                        catch (Exception s_Ex)
                        {
                            s_Error = $"The bank does not load: {s_Ex.GetType().Name}: {s_Ex.Message}";
                        }
                    }

                    s_Blob = (s_Location, s_Assets, s_Error);
                    m_Blobs[s_Package.Name] = s_Blob;
                }

                var s_Static = s_Blob.Location.Data != null && PackageKind(s_Blob.Location.Data) == fb.AntPackagingType.AntPackagingType_Static;
                var s_Objects = s_Blob.Assets?.Objects ?? new List<AntObject>();
                var s_StaticKeyed = s_Objects.FindIndex(p_Object => (p_Object.InstanceId.ReferenceIndex & c_StaticKeyBit) != 0);

                s_Bank = new Bank
                {
                    ProjectId = p_ProjectId, Slot = p_Slot, Package = s_Package, Location = s_Blob.Location, Assets = s_Blob.Assets,
                    Error = s_Blob.Error, Static = s_Static, OrdinalLimit = s_StaticKeyed < 0 ? s_Objects.Count : s_StaticKeyed,
                };

                for (var i = 0; i < s_Objects.Count; ++i)
                    s_Bank.Records.Add(new Record { Bank = s_Bank, Index = i, Object = s_Objects[i], Imports = Imports(s_Objects[i], "").ToList() });

                m_Banks[(p_ProjectId, p_Slot)] = s_Bank;
                IndexBank(s_Bank);

                return s_Bank;
            }

            /// <summary>The package word at the start of the blob, which the loader also accepts byte-swapped.</summary>
            private static fb.AntPackagingType PackageKind(byte[] p_Data)
            {
                var s_Word = BinaryPrimitives.ReadUInt32BigEndian(p_Data);

                if (s_Word > (uint)fb.AntPackagingType.AntPackagingType_AnimationSet)
                    s_Word = BinaryPrimitives.ReverseEndianness(s_Word);

                return (fb.AntPackagingType)s_Word;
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
                var s_Cycle = p_Object.GetType().GetProperty("Cycle")?.GetValue(p_Object) as bool?;
                string s_Payload;
                string? s_Detail = null;
                int? s_Frames = null;

                try
                {
                    switch (p_Object)
                    {
                        case ant.DctAnimationAsset s_Dct:
                            s_Frames = new Decompressor().Decode(s_Dct).Length;
                            s_Payload = "decoded";
                            break;

                        case ant.CurveAnimationAsset s_Curve:
                            var s_Decoded = CurveCodec.Decode(s_Curve);
                            s_Payload = "decoded";
                            if (!s_Decoded.KeyTimesAccounted)
                                s_Detail = "The Keys array does not account for every group's key count.";
                            break;

                        case ant.RawAnimationAsset s_Raw:
                            s_Payload = Samples(s_Raw.Data.Count, s_Raw.QuatCount, s_Raw.Vec3Count, s_Raw.FloatCount, s_Raw.NumKeys, out s_Detail);
                            s_Frames = (int)s_Raw.NumKeys;
                            break;

                        case ant.FrameAnimationAsset s_Frame:
                            s_Payload = Samples(s_Frame.Data.Count, s_Frame.QuatCount, s_Frame.Vec3Count, s_Frame.FloatCount, 1, out s_Detail);
                            s_Frames = 1;
                            break;

                        case ant.VbrAnimationAsset:
                            s_Payload = "notDecoded";
                            s_Detail = "Rime reads the constants of a Vbr clip but not its key stream.";
                            break;

                        default:
                            s_Payload = "notDecoded";
                            s_Detail = $"Rime has no decoder for {p_Object.GetType().Name}.";
                            break;
                    }
                }
                catch (Exception s_Ex)
                {
                    s_Payload = "failed";
                    s_Detail = $"{s_Ex.GetType().Name}: {s_Ex.Message}";
                }

                return new AnimationClip(s_Codec, s_Animation.AnimId, s_Animation.EndFrame, s_Animation.TrimOffset, s_Animation.Additive, s_Cycle,
                    s_Payload, s_Detail, s_Frames);
            }

            /// <summary>Uncompressed clips store every vector channel padded to four floats, as the DCT codec unpacks them.</summary>
            private static string Samples(int p_Count, uint p_Quats, uint p_Vectors, uint p_Floats, uint p_Keys, out string? p_Detail)
            {
                var s_Expected = (long)(p_Quats * 4 + p_Vectors * 4 + p_Floats) * p_Keys;
                p_Detail = p_Count == s_Expected ? null : $"{p_Count} floats for {p_Keys} key(s), expected {s_Expected}.";
                return p_Count == s_Expected ? "decoded" : "sizeMismatch";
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
                    p_Bank.Location.Partition != null, p_Bank.Location.Data == null ? null : p_Bank.Location.Source, p_Bank.Assets != null,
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
                    case fb.AntRef or CtrRefBase:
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
