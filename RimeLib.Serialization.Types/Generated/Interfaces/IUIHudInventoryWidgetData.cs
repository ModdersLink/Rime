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

/// <summary>UIHudInventoryWidgetData, in Havana, Warsaw.</summary>
public interface IUIHudInventoryWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float DisplayDuration { get; set; }
	/// <summary>In Havana.</summary>
	float HideDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> InventoryFont { get; set; }
	/// <summary>In Havana.</summary>
	float ScalePulseDuration { get; set; }
	/// <summary>In Havana.</summary>
	float ScalePulseMagnitude { get; set; }
	/// <summary>In Havana.</summary>
	float ShowDuration { get; set; }
}
