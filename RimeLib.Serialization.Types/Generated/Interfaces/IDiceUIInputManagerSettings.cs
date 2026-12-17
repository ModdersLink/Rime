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

/// <summary>DiceUIInputManagerSettings, in Warsaw.</summary>
public interface IDiceUIInputManagerSettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	bool AutomaticTypingMode { get; set; }
	/// <summary>In Warsaw.</summary>
	float DoubleClickTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScrollWheelDeadZone { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TreatTouchAsMouse { get; set; }
}
