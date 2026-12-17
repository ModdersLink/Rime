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

/// <summary>UIHavanaSoldierProgressionGridWidgetData, in Havana.</summary>
public interface IUIHavanaSoldierProgressionGridWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	List<int> BucketDisplayOrder { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> EmptyItemTemplate { get; set; }
	/// <summary>In Havana.</summary>
	IUIGridStepperConfig GridStepperConfig { get; set; }
	/// <summary>In Havana.</summary>
	string InfoCAI { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ItemTemplate { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor KitIconTintColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> RowTemplate { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollBoxTextOffsetX { get; set; }
}
