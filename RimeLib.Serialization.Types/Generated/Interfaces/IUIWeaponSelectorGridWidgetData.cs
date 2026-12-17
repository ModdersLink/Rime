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

/// <summary>UIWeaponSelectorGridWidgetData, in Havana, Warsaw.</summary>
public interface IUIWeaponSelectorGridWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> CategoryDisplayOrder { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIGridStepperConfig GridStepperConfig { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ItemTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> RowTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint SlotPrimary { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint SlotSecondary { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UnlockEverything { get; set; }
}
