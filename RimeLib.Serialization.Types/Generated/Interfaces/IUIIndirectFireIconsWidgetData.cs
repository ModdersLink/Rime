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

/// <summary>UIIndirectFireIconsWidgetData, in Warsaw.</summary>
public interface IUIIndirectFireIconsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	IUIElementColor CircleColor { get; set; }
	/// <summary>In Warsaw.</summary>
	float CircleExpandDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	float CircleStartSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float CircleTargetSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float CircleThickness { get; set; }
	/// <summary>In Warsaw.</summary>
	UIPlayerFilter PlayerFilter { get; set; }
	/// <summary>In Warsaw.</summary>
	UIVisualWidgetType VisualWidgetType { get; set; }
}
