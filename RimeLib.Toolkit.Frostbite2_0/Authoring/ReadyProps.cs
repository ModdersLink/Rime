using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <remarks>This part has the targets, pickups, cameras and explosive props.</remarks>
public partial class LevelModes
{
    sealed partial class Map
    {
        public void Target(ReadyObject p_Object)
        {
            var s_Target = Prefab(p_Object.Id, p_Object.Asset!, p_Object.Place);

            // The game's target lies down at first. The state stands it up on every client, also on one that joins later.
            var s_Up = Add(p_Object.Id + " up", s_Types.CreateEmpty<ISyncedBoolEntityData>());
            var s_Start = Add(p_Object.Id + " stand", s_Types.CreateEmpty<IDelayEntityData>(p_New =>
            {
                p_New.Realm = Realm.Realm_Server;
                p_New.Delay = 0.1f;
                p_New.AutoStart = true;
                p_New.RunOnce = true;
            }));
            Connect(new Output(s_Start, Id("Out")), s_Up, Id("SetTrue"));
            Connect(new Output(s_Up, Id("OnTrue")), s_Target, Id("Activate"), EventConnectionTargetType.EventConnectionTargetType_ClientAndServer);
            ActionOf(p_Object, "stand", s_Up, "SetTrue");
            OutputOf(p_Object, "fall", s_Target, "Finished");

            var s_Hit = new Output(s_Target, Id("Finished"));
            Connect(s_Hit, s_Up, Id("SetFalse"));

            if (p_Object.Is("again"))
                Connect(After(p_Object.Id + " reset", s_Hit, p_Object.Number("delay")), s_Up, Id("SetTrue"));
        }

        public void Pickup(ReadyObject p_Object)
        {
            var s_Copy = NewLevel.Moved(Key(p_Object.Id + " pickup"), $"{m_Blueprint.Name}_pickup_{p_Object.Id}", Open(p_Object.Asset!));
            var s_Marker = s_Copy.Instances.OfType<IMapMarkerEntityData>().Single();
            s_Marker.Enabled = s_Marker.IsVisible = p_Object.Is("marker");

            if (p_Object.Text("kind") == "ammo")
            {
                var s_Crate = s_Copy.Instances.OfType<IAmmoCrateEntityData>().Single();
                s_Crate.Radius = (float)p_Object.Number("radius");
                s_Crate.RefillDelay = (float)p_Object.Number("refill");
            }
            else
            {
                var s_Pickup = s_Copy.Instances.OfType<IWeaponUnlockPickupEntityData>().Single();
                s_Pickup.DisplayInMiniMap = p_Object.Is("marker");
                s_Pickup.InteractionRadius = (float)p_Object.Number("reach");

                var s_Wait = s_Copy.Instances.OfType<IDelayEntityData>().Single(p_Wait => p_Wait.Realm == Realm.Realm_Server);
                s_Wait.Delay = (float)p_Object.Number("again");
            }

            m_Own.Add(s_Copy);
            Reference(p_Object.Id, s_Copy, At(p_Object.Place));
        }

        /// <summary>A camera that a connection shows. Deployment cameras only change those of the mode.</summary>
        public void Camera(ReadyObject p_Object)
        {
            if (!HasInput(p_Object))
                return;

            var s_Camera = Add(p_Object.Id, s_Types.CreateEmpty<ICameraEntityData>(p_New =>
            {
                p_New.Transform = At(ViewPlace(p_Object));
                p_New.Enabled = true;
                p_New.Priority = 2;
                p_New.NameId = p_Object.Id;
                p_New.Fov = (float)p_Object.Number("fov");
            }));
            var s_State = Sync(p_Object, false, "show", "back", s_Camera, "TakeControl", "ReleaseControl");

            if (p_Object.Number("time") > 0)
            {
                var s_Shown = new Output(s_State, Id("OnTrue"));
                Connect(After(p_Object.Id + " back", s_Shown, p_Object.Number("time")), s_State, Id("SetFalse"));
            }
        }

        public void Explosive(ReadyObject p_Object)
        {
            var s_Source = Open(p_Object.Asset!);
            var s_Blueprint = (IObjectBlueprint)s_Source.PrimaryInstance;
            var s_Part = s_Source.Instances.OfType<IPartComponentData>().Single();
            var s_Added = new List<DataContainerBase>();

            s_Part.IsNetworkable = true;
            s_Blueprint.NeedNetworkId = true;
            s_Blueprint.InterfaceHasConnections = true;
            s_Blueprint.AlwaysCreateEntityBusServer = true;

            var s_Interface = s_Source.Instances.OfType<IInterfaceDescriptorData>().SingleOrDefault();
            if (s_Interface == null)
            {
                s_Interface = Named(p_Object.Id + " interface", s_Types.CreateEmpty<IInterfaceDescriptorData>());
                s_Blueprint.Descriptor = new SharedRef<IInterfaceDescriptorData>(s_Source.PartitionGuid, ((DataContainerBase)s_Interface).InstanceId);
                s_Added.Add((DataContainerBase)s_Interface);
            }

            var s_Self = new SharedRef<IDataContainer>(s_Source.PartitionGuid, ((DataContainerBase)s_Interface).InstanceId);
            var s_Component = new SharedRef<IDataContainer>(s_Source.PartitionGuid, ((DataContainerBase)s_Part).InstanceId);
            s_Interface.InputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = Id("Explode")));
            s_Interface.OutputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = Id("OnDestroyed")));
            s_Blueprint.EventConnections.Add(Event(new Output(s_Self, Id("Explode")), s_Component, Id("MoveToNextHealthState")));
            s_Blueprint.EventConnections.Add(Event(new Output(s_Component, Id("OnDestroyed")), s_Self, Id("OnDestroyed")));

            // The barrel burns for a random time between the hit and the explosion.
            if (s_Part.HealthStates.Count > 2)
            {
                s_Part.HealthStates.RemoveAt(1);
                s_Blueprint.EventConnections.RemoveAll(p_Link => p_Link.SourceEvent.Id == Id("OnHealthState1"));
            }

            var s_Whole = (IHealthStateData)s_Source.FindInstance(s_Part.HealthStates[0].InstanceId)!;
            s_Whole.Health = (float)p_Object.Number("health");

            var s_Blast = s_Source.Instances.OfType<IExplosionEntityData>().SingleOrDefault();
            if (!p_Object.Is("explodes"))
            {
                if (s_Blast != null)
                {
                    var s_Broken = (IHealthStateData)s_Source.FindInstance(s_Part.HealthStates[^1].InstanceId)!;
                    s_Broken.Objects.RemoveAll(p_Ref => p_Ref.InstanceId == ((DataContainerBase)s_Blast).InstanceId);
                }
            }
            else
            {
                // The crate has no explosion and only one state. It gets the explosion of the barrel in a second one.
                if (s_Blast == null)
                {
                    s_Blast = Named(p_Object.Id + " blast", Open("objects/oilbarrel_01/oilbarrel_01").Instances.OfType<IExplosionEntityData>().Single());
                    var s_Broken = Named(p_Object.Id + " broken", s_Types.CreateEmpty<IHealthStateData>(p_New =>
                    {
                        p_New.PartIndex = uint.MaxValue;
                        p_New.PhysicsEnabled = true;
                    }));
                    s_Broken.Objects.Add(new SharedRef<IGameObjectData>(s_Source.PartitionGuid, ((DataContainerBase)s_Blast).InstanceId));
                    s_Part.HealthStates.Add(new SharedRef<IHealthStateData>(s_Source.PartitionGuid, ((DataContainerBase)s_Broken).InstanceId));
                    s_Added.AddRange([(DataContainerBase)s_Blast, (DataContainerBase)s_Broken]);
                }

                s_Blast.BlastDamage = (float)p_Object.Number("blast");
                s_Blast.BlastRadius = (float)p_Object.Number("radius");
                s_Blast.InnerBlastRadius = (float)p_Object.Number("inner");
            }

            var s_Copy = NewLevel.Moved(Key(p_Object.Id + " prop"), $"{m_Blueprint.Name}_prop_{p_Object.Id}", NewLevel.Reached(s_Source, s_Added));
            m_Own.Add(s_Copy);

            var s_Prop = Reference(p_Object.Id, s_Copy, At(p_Object.Place));
            ActionOf(p_Object, "explode", s_Prop, "Explode");
            OutputOf(p_Object, "break", s_Prop, "OnDestroyed");
        }
    }
}
