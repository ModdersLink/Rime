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

/// <summary>SpecialBehavior, in Havana, Warsaw.</summary>
public interface ISpecialBehavior : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowFireWhileTargetIsHidden { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableAimAtGroundWhenNotDoingDamage { get; set; }
	/// <summary>In Havana.</summary>
	bool MatchBurstDamageWithFiring { get; set; }
	/// <summary>In Havana.</summary>
	float NoViewFrustumTestDistance { get; set; }
}
