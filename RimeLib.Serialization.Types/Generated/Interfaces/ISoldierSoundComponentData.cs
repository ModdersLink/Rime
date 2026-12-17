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

/// <summary>SoldierSoundComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierSoundComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AntBoneOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform AntBoneTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform AntTrajectory { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExplosionImpulseMagnitudeThreshold { get; set; }
	float RunPeriod { get; set; }
	float RunVelocityThreshold { get; set; }
	float WalkPeriod { get; set; }
	float WalkVelocityThreshold { get; set; }
}
