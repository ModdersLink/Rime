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

/// <summary>UIHavanaCustomizeRootWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeRootWidgetData : IUIHavanaCustomizeRootBaseWidgetData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BlackMarketWeaponVO { get; set; }
	/// <summary>In Havana.</summary>
	int LoadoutNameMaxLength { get; set; }
}
