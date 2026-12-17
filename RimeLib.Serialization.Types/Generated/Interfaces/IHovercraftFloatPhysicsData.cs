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

/// <summary>HovercraftFloatPhysicsData, in Havana, Venice, Warsaw.</summary>
public interface IHovercraftFloatPhysicsData : IHullFloatPhysicsData
{
	/// <summary>In Havana, Warsaw.</summary>
	float EngineTransitionTime { get; set; }
	float FrontLength { get; set; }
	Vec3 LandFrictionAxisMod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 LandFrictionAxisModEngineOff { get; set; }
	Vec3 LandResistanceAxisMod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LiftModifierEngineOff { get; set; }
	float SideLength { get; set; }
}
