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

/// <summary>UIWeaponAccessoryInfoWidgetData, in Warsaw.</summary>
public interface IUIWeaponAccessoryInfoWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> BackgroundFillData { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor ComparisonDecreasingColor { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor ComparisonIncreasingColor { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor ComparisonNeutralColor { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor DisabledFiremodeColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarStyle> StatbarStyle { get; set; }
}
