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

/// <summary>UIObjectiveHintWidgetData, in Havana, Warsaw.</summary>
public interface IUIObjectiveHintWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	bool AllowRuntimeResizing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AlphaMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string AlphaProperty { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint BlinkCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Cutoff { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Speed { get; set; }
	/// <summary>In Havana.</summary>
	bool UseSmoothing { get; set; }
}
