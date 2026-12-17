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

/// <summary>UIWeaponCompareWidgetData, in Havana, Warsaw.</summary>
public interface IUIWeaponCompareWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> BackgroundFillData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ComparisonDecreasingColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ComparisonIncreasingColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ComparisonNeutralColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor DisabledFiremodeColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Group1VerticalOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ProgressionColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarStyle> StatbarStyle { get; set; }
}
