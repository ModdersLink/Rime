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

/// <summary>PlayerInputTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPlayerInputTriggerEntityData : IEntityData
{
	float AccumulatedValueAtStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClampValueAfterMouseModifier { get; set; }
	bool EnabledFromStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HoldDownTime { get; set; }
	/// <summary>In Havana.</summary>
	bool NonInvertedCamera { get; set; }
	Realm Realm { get; set; }
	bool SendTriggerEvents { get; set; }
	float TrailingValueAtStart { get; set; }
	float ValueModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ValueModifierForMouse { get; set; }
}
