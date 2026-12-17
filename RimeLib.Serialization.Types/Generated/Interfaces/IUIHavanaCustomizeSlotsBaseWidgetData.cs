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

/// <summary>UIHavanaCustomizeSlotsBaseWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeSlotsBaseWidgetData : IUIHavanaCustomizeSelectionGroupWidgetData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> KitSlotSelectorTemplate { get; set; }
	/// <summary>In Havana.</summary>
	string WeaponLicenseLabelId { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> WeaponLicenseSubWidgetTemplate { get; set; }
}
