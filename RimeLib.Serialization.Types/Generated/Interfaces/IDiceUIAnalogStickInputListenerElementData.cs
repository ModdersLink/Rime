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

/// <summary>DiceUIAnalogStickInputListenerElementData, in Warsaw.</summary>
public interface IDiceUIAnalogStickInputListenerElementData : IUIElementEntityData
{
	/// <summary>In Warsaw.</summary>
	DiceUIAnalogStick AnalogStick { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ConsumeInput { get; set; }
	/// <summary>In Warsaw.</summary>
	float DeadZone { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FlipYAxis { get; set; }
	/// <summary>In Warsaw.</summary>
	float TriggerThreshold { get; set; }
}
