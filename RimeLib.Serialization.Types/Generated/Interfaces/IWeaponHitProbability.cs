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

/// <summary>WeaponHitProbability, in Havana, Warsaw.</summary>
public interface IWeaponHitProbability : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	List<float> DistanceProbability { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> DistanceToTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> TargetVisibility { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> VisibleProbability { get; set; }
}
