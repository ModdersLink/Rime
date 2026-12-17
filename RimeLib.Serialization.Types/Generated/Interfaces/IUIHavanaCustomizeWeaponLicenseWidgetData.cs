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

/// <summary>UIHavanaCustomizeWeaponLicenseWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeWeaponLicenseWidgetData : IUIHavanaCustomizeItemScrollingListItemWidgetData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundInactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBGInactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor InactiveIconColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelInactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PriceInactiveStyle { get; set; }
}
