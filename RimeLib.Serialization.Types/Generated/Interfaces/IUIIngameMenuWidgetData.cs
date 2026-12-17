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

/// <summary>UIIngameMenuWidgetData, in Havana, Warsaw.</summary>
public interface IUIIngameMenuWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	UIElementAlignment HorizonalAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint HorizontalPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextAnimationSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextAnimationWidth { get; set; }
	/// <summary>In Havana.</summary>
	float TextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextRightSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementAlignment VerticalAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint VerticalSpacing { get; set; }
}
