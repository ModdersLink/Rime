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

/// <summary>UIObjectiveStatusBarWidgetData, in Havana, Warsaw.</summary>
public interface IUIObjectiveStatusBarWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float BlinkRate { get; set; }
	/// <summary>In Havana.</summary>
	bool CenterConquestIcons { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ConquestIconMargins { get; set; }
	/// <summary>In Havana.</summary>
	int ItemsPerLine { get; set; }
}
