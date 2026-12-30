using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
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

            var s_State = Named(s_Name + " state", new VisualEnvironmentEntityData
            {
                Transform = Place([0, 0, 0], 0), Enabled = true, RuntimeComponentCount = 1,
                IsEventConnectionTarget = (sbyte)Realm.Realm_Client, IsPropertyConnectionTarget = (sbyte)Realm.Realm_Client,
            });
            s_State.Components.Add(new CtrRef<GameObjectData>(s_Partition, s_Fog.InstanceId));

            var s_Look = Named(s_Name + " look", new VisualEnvironmentBlueprint
            {
                Name = $"{m_Blueprint.Name}/{s_Name}_fog",
                Object = new CtrRef<GameObjectData>(s_Partition, s_State.InstanceId),
            });
            m_Own.Add(Partition(s_Partition, s_Look, s_State, s_Fog));

            // Above the environments of the game. Where zones overlap, the one that was added last wins.
            var s_Reference = Add(s_Name, new VisualEnvironmentReferenceObjectData
            {
                Blueprint = new CtrRef<Blueprint>(s_Partition, s_Look.InstanceId),
                BlueprintTransform = At(p_Object.Place), Priority = 6000 + m_Added.Count,
            });

            var s_Area = Add(s_Name + " distance", new AreaProximityEntityData
            {
                Realm = Realm.Realm_Client, AutoStart = true, UpdatePass = UpdatePass.UpdatePass_PostFrame,
                ProximityDistance = (float)p_Object.Number("fade"),
            });
            Link(s_Area, Id("Geometry"), Box(p_Object));
            Feed(s_Area, Id("Out"), s_Reference, Id("Visibility"));
        }

        /// <summary>The fog of a zone, with the curves and colors of its look.</summary>
        static FogComponentData FogLook(ReadyObject p_Object)
        {
            var s_Start = (float)p_Object.Number("from");
            var s_End = (float)p_Object.Number("to");
            var s_Fog = new FogComponentData
            {
                Transform = Place([0, 0, 0], 0), Realm = Realm.Realm_Client, Enable = true,
                FogDistanceMultiplier = 1, FogGradientEnable = true, Start = s_Start, End = s_End,
                Curve = new Vec4 { x = 0.477f, y = -1.269f, z = 1.281f, w = -0.021f },
                FogColorEnable = true, FogColorStart = s_Start, FogColorEnd = s_End,
                FogColorCurve = new Vec4 { x = 0.204f, y = 0.044f, z = 0.112f, w = 0.006f },
                FogColor = new Vec3 { x = 0.227f, y = 0.422f, z = 0.548f },
                TransparencyFadeEnd = 1000, TransparencyFadeClamp = 1, HeightFogEnable = true,
                HeightFogAltitude = (float)p_Object.Y, HeightFogDepth = (float)p_Object.Number("h"), HeightFogVisibilityRange = 100,
                IsEventConnectionTarget = (sbyte)Realm.Realm_None, IsPropertyConnectionTarget = (sbyte)Realm.Realm_None,
            };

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
