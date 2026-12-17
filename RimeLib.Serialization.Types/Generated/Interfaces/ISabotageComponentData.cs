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

/// <summary>SabotageComponentData, in Havana.</summary>
public interface ISabotageComponentData : IBoneComponentData
{
	/// <summary>In Havana.</summary>
	bool Armed { get; set; }
	/// <summary>In Havana.</summary>
	float DestroyDelay { get; set; }
	/// <summary>In Havana.</summary>
	bool DestroyOnTrigger { get; set; }
	/// <summary>In Havana.</summary>
	bool DoRaycastCheck { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 InteractionOffset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ProjectileToAttach { get; set; }
	/// <summary>In Havana.</summary>
	float TriggerSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float TriggerThrottle { get; set; }
}
