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

/// <summary>RFJammerWeaponData, in Havana.</summary>
public interface IRFJammerWeaponData : IWeaponData
{
	/// <summary>In Havana.</summary>
	float CursorIconAlpha { get; set; }
	/// <summary>In Havana.</summary>
	string CursorIconName { get; set; }
	/// <summary>In Havana.</summary>
	UIIconState CursorIconState { get; set; }
	/// <summary>In Havana.</summary>
	float ImpactedDeviceJamDuration { get; set; }
	/// <summary>In Havana.</summary>
	float OverheatedIconAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float OverheatedIconBlinkInterval { get; set; }
	/// <summary>In Havana.</summary>
	UIIconState OverheatedIconState { get; set; }
	/// <summary>In Havana.</summary>
	float PulseIconAlphaEnd { get; set; }
	/// <summary>In Havana.</summary>
	float PulseIconAlphaStart { get; set; }
	/// <summary>In Havana.</summary>
	float PulseIconAlphaStartTimeFrac { get; set; }
	/// <summary>In Havana.</summary>
	float PulseIconGrowTime { get; set; }
	/// <summary>In Havana.</summary>
	string PulseIconName { get; set; }
	/// <summary>In Havana.</summary>
	float PulseIconSizeEnd { get; set; }
	/// <summary>In Havana.</summary>
	float PulseIconSizeStart { get; set; }
	/// <summary>In Havana.</summary>
	UIIconState PulseIconState { get; set; }
	/// <summary>In Havana.</summary>
	float PulseRadius { get; set; }
}
