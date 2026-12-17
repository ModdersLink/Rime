///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>HullFloatPhysicsData, in Havana, Venice, Warsaw.</summary>
public interface IHullFloatPhysicsData : IFloatPhysicsData
{
	float AngularDampening { get; set; }
	float Depth { get; set; }
	float FrictionThrottleModifier { get; set; }
	float FrontCurveDegree { get; set; }
	float Length { get; set; }
	float LiftModifier { get; set; }
	float NonEngineSteer { get; set; }
	float NonEngineSteerMaxSpeed { get; set; }
	float NonEngineSteerMinSpeed { get; set; }
	Vec3 Offset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SampleHeightModifier { get; set; }
	float SideCurveDegree { get; set; }
	int SubSurfaceSplits { get; set; }
	float SupportSizeMod { get; set; }
	float WaterDampeningMod { get; set; }
	Vec3 WaterFrictionAxisMod { get; set; }
	Vec3 WaterResistanceAxisMod { get; set; }
	float Width { get; set; }
}
