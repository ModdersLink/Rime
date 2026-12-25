using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Whether a soldier can use the stations of a rush that is made from another engine's level. The game shows that a station
    /// can be armed only to one who sees a point in it from nearby.
    /// </summary>
    internal static class LevelStationCheck
    {
        /// <summary>The point of the game's station, which is on its front, and how far from it a soldier may be.</summary>
        private static readonly Vector3 s_Point = new(0, 0.8f, -0.22f);
        private const float c_Reach = 1.5f;

        /// <summary>The height of the eyes of a soldier who stands.</summary>
        private const float c_Eyes = 1.6f;

        /// <summary>From where on its front a soldier looks at it: from the middle and from a step to each side.</summary>
        private static readonly float[] s_Sides = [0, -MathF.PI / 6, MathF.PI / 6];

        /// <summary>How far a station may be above the floor or in it.</summary>
        private const double c_Off = 0.2;

        /// <summary>What is wrong with the stations of a level, a line for each fault.</summary>
        public static IEnumerable<string> Faults(ImportedLevel p_Level)
        {
            var s_Surfaces = new LevelSurfaces(p_Level.Models, p_Level.Placements, p_Level.Ground.Height, p_Level.Texture);
            foreach (var (s_Stage, s_Place) in p_Level.Setup.Stages.Index().SelectMany(p_S => p_S.Item.Stations.Select(p_At => (p_S.Index + 1, p_At))))
            {
                var s_Name = $"STATION of stage {s_Stage} at {s_Place[0]:0.0} {s_Place[1]:0.0}";
                var s_Ground = p_Level.Ground.Height(s_Place[0], s_Place[1]);
                var s_Height = s_Place.Length > 3 ? s_Place[3] : s_Ground;
                var s_Floor = s_Surfaces.Floor(s_Place[0], s_Height, s_Place[1], LevelSurfaces.Station);
                if (System.Math.Abs(s_Height - s_Floor) > c_Off)
                    yield return $"{s_Name} is {s_Height - s_Floor:0.0} m above the floor";

                var s_Turned = Matrix4x4.CreateRotationY((float)(s_Place[2] * System.Math.PI / 180)) * Matrix4x4.CreateTranslation((float)s_Place[0], (float)s_Height, (float)s_Place[1]);
                Vector3 At(Vector3 p_Local) => Vector3.Transform(p_Local, s_Turned);

                // The distance along the ground that is within reach at the height of the eyes.
                var s_Along = MathF.Sqrt(c_Reach * c_Reach - (c_Eyes - s_Point.Y) * (c_Eyes - s_Point.Y));
                var s_Hiding = s_Sides
                    .Select(p_Angle => s_Surfaces.Between(At(s_Point + new Vector3(s_Along * MathF.Sin(p_Angle), c_Eyes - s_Point.Y, -s_Along * MathF.Cos(p_Angle))), At(s_Point))).OfType<ImportedModel>().ToList();
                if (s_Hiding.Count == s_Sides.Length)
                    yield return $"{s_Name} has {s_Hiding[0].Name} in front of it: it cannot be armed there";
            }
        }
    }
}
