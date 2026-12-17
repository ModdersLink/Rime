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

/// <summary>UnderFireTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IUnderFireTriggerEntityData : ITriggerEntityData
{
	float CoolDownTime { get; set; }
	bool DisableIfTrackEntityIsLost { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnoreAIProjectileImpacts { get; set; }
	bool IndicateHit { get; set; }
	float Radius { get; set; }
	bool RandomYaw { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SendPlayerEvent { get; set; }
	AreaTriggerInclude TriggeredBy { get; set; }
}
