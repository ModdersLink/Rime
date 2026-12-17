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

/// <summary>BFIdleBehaviorEntityData, in Havana, Warsaw.</summary>
public interface IBFIdleBehaviorEntityData : IBFParameterEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AimingTargetDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowAimingWhileScripted { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IdleReadiness IdleReadiness { get; set; }
}
