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

/// <summary>UISoldierProgressionGridWidgetData, in Warsaw.</summary>
public interface IUISoldierProgressionGridWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	string AccessoryInfoCAI { get; set; }
	/// <summary>In Warsaw.</summary>
	IList<ScoringBucket> BucketDisplayOrder { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> EmptyItemTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	string EnableInputProperty { get; set; }
	/// <summary>In Warsaw.</summary>
	string GadgetInfoCAI { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIGridStepperConfig GridStepperConfig { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ItemTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> RowTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	string WeaponAccessoriesCAI { get; set; }
	/// <summary>In Warsaw.</summary>
	string WeaponCompareCAI { get; set; }
}
