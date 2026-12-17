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

/// <summary>UIHighlightWidgetData, in Havana, Warsaw.</summary>
public interface IUIHighlightWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IUIElementColor NewIconHighlightedTint { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor NewIconNormalTint { get; set; }
}
