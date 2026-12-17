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

/// <summary>UIHavanaCustomizeSlotsWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeSlotsWidgetData : IUIHavanaCustomizeSlotsBaseWidgetData
{
	/// <summary>In Havana.</summary>
	bool AllowBackToDeploy { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ClassSubWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	List<string> CustomizationStateCategoryNames { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LoadoutTemplateDisabledSubWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LoadoutTemplateSubWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationInfoSubWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SPBadKitSlotSelectorTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SPGoodKitSlotSelectorTemplate { get; set; }
}
