using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <remarks>This part connects the outputs of ready-made objects with the actions of others.</remarks>
public partial class LevelModes
{
    readonly record struct Output(ICtrRef<IDataContainer> Source, int Event);

    static IEventConnection Event(Output p_From, ICtrRef<IDataContainer> p_To, int p_Event,
        EventConnectionTargetType p_Type = EventConnectionTargetType.EventConnectionTargetType_Server)
    {
        return s_Types.CreateEmpty<IEventConnection>(p_New =>
        {
            p_New.Source = p_From.Source;
            p_New.SourceEvent = s_Types.CreateEmpty<IEventSpec>(p_Spec => p_Spec.Id = p_From.Event);
            p_New.Target = p_To;
            p_New.TargetEvent = s_Types.CreateEmpty<IEventSpec>(p_Spec => p_Spec.Id = p_Event);
            p_New.TargetType = p_Type;
        });
    }

    sealed partial class Map
    {
        // By the id of the ready-made object.
        readonly Dictionary<(string Id, string Output), Output> m_Outputs = new();
        readonly Dictionary<(string Id, string Action), (ICtrRef<IDataContainer> Target, int Event)> m_Actions = new();

        /// <summary>Whether a connection leads to an object.</summary>
        public bool HasInput(ReadyObject p_Object) => Ready.Any(p_Source => p_Source.Links.Any(p_Link => p_Link.Target == p_Object.Id));

        public void Connect(Output p_From, ICtrRef<IDataContainer> p_To, int p_Event,
            EventConnectionTargetType p_Type = EventConnectionTargetType.EventConnectionTargetType_Server)
        {
            m_Blueprint.EventConnections.Add(Event(p_From, p_To, p_Event, p_Type));

            if (m_Added.TryGetValue(p_To.InstanceId, out var s_Target))
                s_Target.IsEventConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
        }

        /// <summary>Tells which event of an entity is an output of an object.</summary>
        public void OutputOf(ReadyObject p_Object, string p_Output, ICtrRef<IDataContainer> p_From, string p_Event)
        {
            if (!p_Object.Links.Any(p_Link => p_Link.Output == p_Output))
                return;

            var s_Source = new Output(p_From, Id(p_Event));
            if (p_Object.Type == "trigger" && Team(p_Object) != TeamId.TeamNeutral)
            {
                var s_Filter = Add(p_Object.Id + " " + p_Output, s_Types.CreateEmpty<ITeamFilterEntityData>(p_New =>
                {
                    p_New.Realm = Realm.Realm_Server;
                    p_New.Team = Team(p_Object);
                }));
                Connect(s_Source, s_Filter, Id("In"));
                s_Source = new Output(s_Filter, Id("OnTriggeredByMatchingTeam"));
            }

            m_Outputs.Add((p_Object.Id, p_Output), s_Source);
        }

        /// <summary>Takes the outputs of a station from the logic of Rush, which has the station.</summary>
        public void StationOutputs(ReadyObject p_Station, ICtrRef<IDataContainer> p_Logic)
        {
            foreach (var (s_Output, s_Event) in ConnectedOutputs(p_Station))
                m_Outputs.Add((p_Station.Id, s_Output), new Output(p_Logic, s_Event));
        }

        /// <summary>Takes them from inputs of this prefab. The logic is outside of it on a level of the game.</summary>
        public void StationInputs(ReadyObject p_Station)
        {
            m_Blueprint.InterfaceHasConnections = true;
            m_Blueprint.AlwaysCreateEntityBusServer = true;
            foreach (var (_, s_Event) in ConnectedOutputs(p_Station))
                m_Interface.InputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = s_Event));

            StationOutputs(p_Station, Self);
        }

        /// <summary>Tells which event of an entity does an action of an object.</summary>
        public void ActionOf(ReadyObject p_Object, string p_Action, ICtrRef<IDataContainer> p_To, string p_Event)
        {
            if (HasInput(p_Object))
                m_Actions.Add((p_Object.Id, p_Action), (p_To, Id(p_Event)));
        }

        public void EnableActions(ReadyObject p_Object, ICtrRef<IDataContainer> p_To)
        {
            ActionOf(p_Object, "on", p_To, "Enable");
            ActionOf(p_Object, "off", p_To, "Disable");
        }

        /// <summary>Gives the connections of a group, such as a flag or a base with vehicles, a way through its interface.</summary>
        void Expose(Map p_Group, string p_Name)
        {
            if (p_Group.m_Actions.Count == 0 && p_Group.m_Outputs.Count == 0)
                return;

            var s_Reference = new SharedRef<IDataContainer>(m_Objects, new DataContainerId.Guid(Key(p_Name)));
            p_Group.m_Blueprint.InterfaceHasConnections = true;
            p_Group.m_Blueprint.AlwaysCreateEntityBusServer = true;

            foreach (var (s_Key, s_Output) in p_Group.m_Outputs)
            {
                var s_Field = Id(s_Key.Id + " " + s_Key.Output);
                p_Group.m_Interface.OutputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = s_Field));
                p_Group.Connect(s_Output, p_Group.Self, s_Field);
                m_Outputs.Add(s_Key, new Output(s_Reference, s_Field));
            }

            foreach (var (s_Key, s_Action) in p_Group.m_Actions)
            {
                var s_Field = Id(s_Key.Id + " " + s_Key.Action);
                p_Group.m_Interface.InputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = s_Field));
                p_Group.Connect(new Output(p_Group.Self, s_Field), s_Action.Target, s_Action.Event);
                m_Actions.Add(s_Key, (s_Reference, s_Field));
            }
        }

        /// <summary>An output some seconds later.</summary>
        public Output After(string p_Name, Output p_From, double p_Seconds)
        {
            if (p_Seconds == 0)
                return p_From;

            var s_Wait = Add(p_Name, s_Types.CreateEmpty<IDelayEntityData>(p_New =>
            {
                p_New.Realm = Realm.Realm_Server;
                p_New.Delay = (float)p_Seconds;
            }));
            Connect(p_From, s_Wait, Id("In"));

            return new Output(s_Wait, Id("Out"));
        }

        /// <summary>Makes the connections between the objects that are placed.</summary>
        public void Connections()
        {
            foreach (var s_Object in Ready.OrderBy(p_Object => p_Object.Id, StringComparer.Ordinal))
            {
                foreach (var s_Link in s_Object.Links)
                {
                    // The mode can have only one of the two, and Rush can have fewer stages than the base of a vehicle needs.
                    if (!m_Outputs.TryGetValue((s_Object.Id, s_Link.Output), out var s_Source) ||
                        !m_Actions.TryGetValue((s_Link.Target, s_Link.Action), out var s_Target))
                        continue;

                    var s_Name = $"{s_Object.Id} delay {m_Blueprint.EventConnections.Count}";
                    Connect(After(s_Name, s_Source, s_Link.Delay), s_Target.Target, s_Target.Event);
                }
            }

            // The parent of this group has nothing left to connect.
            m_Actions.Clear();
            m_Outputs.Clear();
        }

        /// <summary>
        /// Two actions that turn something of the clients on and off. The server keeps the state, so a client that joins later
        /// gets it too.
        /// </summary>
        /// <returns>The state, which has the events OnTrue and OnFalse.</returns>
        public ICtrRef<IDataContainer> Sync(ReadyObject p_Object, bool p_Initial, string p_Start, string p_Stop,
            ICtrRef<IDataContainer> p_Target, string p_On, string p_Off,
            EventConnectionTargetType p_Type = EventConnectionTargetType.EventConnectionTargetType_Client)
        {
            var s_State = Add(p_Object.Id + " state", s_Types.CreateEmpty<ISyncedBoolEntityData>(p_New => p_New.In = p_Initial));
            ActionOf(p_Object, p_Start, s_State, "SetTrue");
            ActionOf(p_Object, p_Stop, s_State, "SetFalse");
            Connect(new Output(s_State, Id("OnTrue")), p_Target, Id(p_On), p_Type);
            Connect(new Output(s_State, Id("OnFalse")), p_Target, Id(p_Off), p_Type);

            return s_State;
        }
    }
}
