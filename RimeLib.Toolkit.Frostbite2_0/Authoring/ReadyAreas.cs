using Rime.Serialization.Types;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <remarks>This part has the ready-made objects that act on players in an area or near them.</remarks>
public partial class LevelModes
{
    sealed partial class Map
    {
        /// <summary>A box that stands on the place of its object.</summary>
        ICtrRef<IDataContainer> Box(ReadyObject p_Object)
        {
            var s_Transform = At(p_Object.Place);
            var s_Half = new Vec3
            {
                x = (float)p_Object.Number("w") / 2,
                y = (float)p_Object.Number("h") / 2,
                z = (float)p_Object.Number("d") / 2,
            };
            s_Transform.trans.y += s_Half.y;

            return Add(p_Object.Id + " box", s_Types.CreateEmpty<IOBBData>(p_New =>
            {
                p_New.Transform = s_Transform;
                p_New.HalfExtents = s_Half;
            }));
        }

        ICtrRef<IDataContainer> Geometry(ReadyObject p_Object)
        {
            if (p_Object.Text("shape") == "circle")
                return Add(p_Object.Id + " sphere", s_Types.CreateEmpty<ISphereData>(p_New =>
                {
                    p_New.Position = At(p_Object.Place).trans;
                    p_New.Radius = (float)p_Object.Number("radius");
                }));

            if (p_Object.Text("shape") == "corners" && p_Object.Points is { Length: >= 3 } s_Corners)
                return Add(p_Object.Id + " area", s_Types.CreateEmpty<IVolumeVectorShapeData>(p_New =>
                {
                    p_New.Points = [..s_Corners.Select(p_Point => At([p_Point.X, p_Point.Z, 0, p_Object.Y]).trans)];
                    p_New.Normals = [..s_Corners.Select(_ => new Vec3 { y = 1 })];
                    p_New.Height = (float)p_Object.Number("h");
                    p_New.IsClosed = true;
                }));

            return Box(p_Object);
        }

        public void Trigger(ReadyObject p_Object)
        {
            var s_Area = Add(p_Object.Id, s_Types.CreateEmpty<IGeometryTriggerEntityData>(p_New =>
            {
                p_New.Transform = At(p_Object.Place);
                p_New.GeometryTransform = Place([0, 0, 0], 0);
                p_New.Enabled = p_Object.Is("enabled");
                p_New.RunOnce = p_Object.Text("often") == "once";
                p_New.TriggerOnLeaveOnDeath = true;
                p_New.ResetOnEnable = true;
                p_New.Include = p_Object.Text("who") switch
                {
                    "all" => AreaTriggerInclude.ATAll,
                    "bots" => AreaTriggerInclude.ATAI,
                    "foot" => AreaTriggerInclude.ATPlayersNotInVehicle,
                    _ => AreaTriggerInclude.ATPlayers,
                };
            }));
            Link(s_Area, Id("Geometry"), Geometry(p_Object));
            OutputOf(p_Object, "enter", s_Area, "OnEnter");
            OutputOf(p_Object, "leave", s_Area, "OnLeave");
            EnableActions(p_Object, s_Area);
        }

        public void Damage(ReadyObject p_Object)
        {
            var s_Damage = Add(p_Object.Id, s_Types.CreateEmpty<IDamageAreaTriggerEntityData>(p_New =>
            {
                p_New.Transform = At(p_Object.Place);
                p_New.Enabled = p_Object.Is("enabled");
                p_New.DamageCharacters = true;
                p_New.DamageVehicles = p_Object.Is("vehicles");
                p_New.DamageTime = -1;
                p_New.DamagePerSecond = p_Object.Is("kill") ? 100000 : (float)p_Object.Number("dps");
            }));
            Link(s_Damage, Id("Geometry"), Geometry(p_Object));
            StartDamage(p_Object, s_Damage, p_Object.Number("after"), p_Object.Is("enabled"));
            EnableActions(p_Object, s_Damage);
        }

        /// <summary>Starts the damage of an area some seconds after it is enabled. Enabling alone does not start it.</summary>
        public void StartDamage(ReadyObject p_Object, ICtrRef<IDataContainer> p_Damage, double p_After, bool p_Enabled)
        {
            var s_Wait = Add(p_Object.Id + " damage delay", s_Types.CreateEmpty<IDelayEntityData>(p_New =>
            {
                p_New.Realm = Realm.Realm_Server;
                p_New.Delay = (float)p_After;
                p_New.AutoStart = p_Enabled;
                p_New.RemoveDuplicateEvents = true;
            }));
            Connect(new Output(s_Wait, Id("Out")), p_Damage, Id("DamageArea"));
            Connect(new Output(p_Damage, Id("OnEnabled")), s_Wait, Id("Restart"));
        }

        public void Switch(ReadyObject p_Object)
        {
            var s_Switch = Add(p_Object.Id, s_Types.CreateEmpty<IGameInteractionEntityData>(p_New =>
            {
                p_New.Transform = At(p_Object.Place);
                p_New.Enabled = p_Object.Is("enabled");
                p_New.UseWithinRadius = (float)p_Object.Number("radius");
                p_New.UseWithinAngle = 360;
                p_New.InputAction = EntryInputActionEnum.EIAInteract;
                p_New.TeamId = Team(p_Object);
                p_New.HoldToInteractTime = (float)p_Object.Number("hold");
                p_New.DelayBetweenUses = 0.1f;
                p_New.MaxUses = p_Object.Text("often") == "once" ? 1u : 0u;
                p_New.InteractionSid = p_Object.Text("label");
                p_New.InteractingSid = p_Object.Text("label");
                p_New.TestIfOccluded = true;
            }));
            OutputOf(p_Object, "use", s_Switch, "OnInteraction");
            EnableActions(p_Object, s_Switch);
        }

        public void Door(ReadyObject p_Object)
        {
            var s_IsWire = p_Object.Text("door") == "wire";
            var s_Copy = NewLevel.Moved(Key(p_Object.Id + " door"), $"{m_Blueprint.Name}_door_{p_Object.Id}", Open(p_Object.Asset!));
            var s_Blueprint = (IPrefabBlueprint)s_Copy.PrimaryInstance;
            var s_Interface = s_Copy.Instances.OfType<IInterfaceDescriptorData>().Single();
            var s_Self = new SharedRef<IDataContainer>(s_Copy.PartitionGuid, ((DataContainerBase)s_Interface).InstanceId);

            s_Blueprint.InterfaceHasConnections = true;
            s_Blueprint.AlwaysCreateEntityBusClient = true;
            s_Blueprint.AlwaysCreateEntityBusServer = true;
            s_Blueprint.NeedNetworkId = true;
            foreach (var s_Trigger in s_Copy.Instances.OfType<IGeometryTriggerEntityData>())
                s_Trigger.Enabled = false;

            // The metro gates have no input. Their trigger starts the tracks that move them.
            if (!s_IsWire)
            {
                s_Interface.InputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = Id("Activate")));
                s_Interface.InputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = Id("Deactivate")));

                foreach (var s_Track in s_Blueprint.EventConnections.Where(p_Event => p_Event.SourceEvent.Id == Id("OnEnter")).ToList())
                {
                    s_Track.Source = s_Self;
                    s_Track.SourceEvent = s_Types.CreateEmpty<IEventSpec>(p_New => p_New.Id = Id("Activate"));
                    s_Track.TargetType = EventConnectionTargetType.EventConnectionTargetType_ClientAndServer;
                    s_Blueprint.EventConnections.Add(Event(new Output(s_Self, Id("Deactivate")), s_Track.Target, Id("PlayFirstFrame"),
                        EventConnectionTargetType.EventConnectionTargetType_ClientAndServer));
                }
            }

            m_Own.Add(s_Copy);

            // The wire door extends from its hinge along Z. The arrow marks the way through its middle.
            var s_Frame = At(p_Object.Place);
            if (s_IsWire)
                s_Frame = LevelComposer.ToWorld(Place([-0.65, 0, 90], 0), s_Frame);

            var s_Door = Reference(p_Object.Id, s_Copy, s_Frame);
            var s_State = Sync(p_Object, false, "open", "close", s_Door, "Activate", "Deactivate",
                EventConnectionTargetType.EventConnectionTargetType_ClientAndServer);
            OutputOf(p_Object, "open", s_State, "OnTrue");

            if (p_Object.Text("opens") == "near")
            {
                var s_Area = Add(p_Object.Id + " near", s_Types.CreateEmpty<IGeometryTriggerEntityData>(p_New =>
                {
                    p_New.Transform = At(p_Object.Place);
                    p_New.Enabled = true;
                    p_New.Include = AreaTriggerInclude.ATPlayers;
                    p_New.Radius = (float)p_Object.Number("radius");
                    p_New.TriggerOnLeaveOnDeath = true;
                }));
                Connect(new Output(s_Area, Id("OnEnter")), s_State, Id("SetTrue"));
            }

            if (p_Object.Number("close") > 0)
            {
                var s_Opened = new Output(s_State, Id("OnTrue"));
                Connect(After(p_Object.Id + " close", s_Opened, p_Object.Number("close")), s_State, Id("SetFalse"));
            }
        }

        public void Zone(ReadyObject p_Object)
        {
            var s_Area = Add(p_Object.Id, s_Types.CreateEmpty<ISoundAreaEntityData>(p_New =>
            {
                p_New.Sound = AssetOf<ISoundAsset>(p_Object);
                p_New.FadeWidth = (float)p_Object.Number("fade");
                p_New.ProximityMultiplier = 1;
                p_New.FadeCurve = FadeCurveType.FadeCurveType_SineAmplitude;
            }));
            var s_Impulse = Open("sound/impulse_responses/ir_indoor_big_room");
            var s_Reverb = Add(p_Object.Id + " room", s_Types.CreateEmpty<IIrReverbEntityData>(p_New =>
            {
                p_New.ImpulseResponse = new SharedRef<IImpulseResponseAsset>(s_Impulse.PartitionGuid, s_Impulse.PrimaryInstance.InstanceId);
                p_New.Gain = (float)p_Object.Number("gain");
            }));
            Link(s_Area, Id("Geometry"), Box(p_Object));
            Feed(s_Area, Id("Proximity"), s_Reverb, Id("Volume"));
        }
    }
}
