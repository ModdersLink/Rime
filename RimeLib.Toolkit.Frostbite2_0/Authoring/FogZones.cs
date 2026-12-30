using Rime.Serialization.Types;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <remarks>This part has the fog zones of the ready-made objects.</remarks>
public partial class LevelModes
{
    sealed partial class Map
    {
        /// <summary>Places a box that has its own fog. The fog gets thicker over the distance to the edge that the zone sets.</summary>
        public void Fog(ReadyObject p_Object)
        {
            var s_Name = p_Object.Id;
            var s_Partition = Key(s_Name + " environment");
            var s_Fog = Named(s_Name + " fog", FogLook(p_Object));

            var s_State = Named(s_Name + " state", s_Types.CreateEmpty<IVisualEnvironmentEntityData>(p_New =>
            {
                p_New.Transform = Place([0, 0, 0], 0);
                ((IGameEntityData)p_New).Enabled = true;
                p_New.RuntimeComponentCount = 1;
                p_New.IsEventConnectionTarget = (sbyte)Realm.Realm_Client;
                p_New.IsPropertyConnectionTarget = (sbyte)Realm.Realm_Client;
            }));
            ((IGameEntityData)s_State).Components.Add(new SharedRef<IGameObjectData>(s_Partition, ((DataContainerBase)s_Fog).InstanceId));

            var s_Look = Named(s_Name + " look", s_Types.CreateEmpty<IVisualEnvironmentBlueprint>(p_New =>
            {
                p_New.Name = $"{m_Blueprint.Name}/{s_Name}_fog";
                p_New.Object = new SharedRef<IGameObjectData>(s_Partition, ((DataContainerBase)s_State).InstanceId);
            }));
            m_Own.Add(Partition(s_Partition, s_Look, (DataContainerBase)s_State, (DataContainerBase)s_Fog));

            // Above the environments of the game. Where zones overlap, the one that was added last wins.
            var s_Reference = Add(s_Name, s_Types.CreateEmpty<IVisualEnvironmentReferenceObjectData>(p_New =>
            {
                p_New.Blueprint = new SharedRef<IBlueprint>(s_Partition, ((DataContainerBase)s_Look).InstanceId);
                p_New.BlueprintTransform = At(p_Object.Place);
                p_New.Priority = 6000 + m_Added.Count;
            }));

            var s_Area = Add(s_Name + " distance", s_Types.CreateEmpty<IAreaProximityEntityData>(p_New =>
            {
                p_New.Realm = Realm.Realm_Client;
                p_New.AutoStart = true;
                p_New.UpdatePass = UpdatePass.UpdatePass_PostFrame;
                p_New.ProximityDistance = (float)p_Object.Number("fade");
            }));
            Link(s_Area, Id("Geometry"), Box(p_Object));
            Feed(s_Area, Id("Out"), s_Reference, Id("Visibility"));
        }

        /// <summary>The fog of a zone, with the curves and colors of its look.</summary>
        static IFogComponentData FogLook(ReadyObject p_Object)
        {
            var s_Start = (float)p_Object.Number("from");
            var s_End = (float)p_Object.Number("to");
            var s_Fog = s_Types.CreateEmpty<IFogComponentData>(p_New =>
            {
                p_New.Transform = Place([0, 0, 0], 0);
                p_New.Realm = Realm.Realm_Client;
                p_New.Enable = true;
                p_New.FogDistanceMultiplier = 1;
                p_New.FogGradientEnable = true;
                p_New.Start = s_Start;
                p_New.End = s_End;
                p_New.Curve = new Vec4 { x = 0.477f, y = -1.269f, z = 1.281f, w = -0.021f };
                p_New.FogColorEnable = true;
                p_New.FogColorStart = s_Start;
                p_New.FogColorEnd = s_End;
                p_New.FogColorCurve = new Vec4 { x = 0.204f, y = 0.044f, z = 0.112f, w = 0.006f };
                p_New.FogColor = new Vec3 { x = 0.227f, y = 0.422f, z = 0.548f };
                p_New.TransparencyFadeEnd = 1000;
                p_New.TransparencyFadeClamp = 1;
                p_New.HeightFogEnable = true;
                p_New.HeightFogAltitude = (float)p_Object.Y;
                p_New.HeightFogDepth = (float)p_Object.Number("h");
                p_New.HeightFogVisibilityRange = 100;
                p_New.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
                p_New.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
            });

            switch (p_Object.Text("look"))
            {
                case "dust":
                    s_Fog.Curve = new Vec4 { z = 0.12f };
                    s_Fog.FogColorCurve = new Vec4 { y = -0.8f, z = 1.7f };
                    s_Fog.FogColor = new Vec3 { x = 0.75f, y = 0.36f, z = 0.09f };
                    break;

                case "smoke":
                    s_Fog.FogGradientEnable = false;
                    s_Fog.FogColorCurve = new Vec4 { y = -0.65f, z = 1.6f };
                    s_Fog.FogColor = new Vec3 { x = 0.028f, y = 0.029f, z = 0.030f };
                    break;

                case "dark":
                    s_Fog.FogGradientEnable = false;
                    s_Fog.FogColorCurve = new Vec4 { z = 1 };
                    s_Fog.FogColor = new Vec3 { x = 0.001f, y = 0.002f, z = 0.005f };
                    break;
            }

            return s_Fog;
        }
    }
}
