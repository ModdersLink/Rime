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

/// <summary>UIHavanaCustomizeItemInfoWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeItemInfoWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IStatBarInfo Accuracy { get; set; }
	/// <summary>In Havana.</summary>
	string BadCopLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string CamoEditableText { get; set; }
	/// <summary>In Havana.</summary>
	string CamoNotEditableText { get; set; }
	/// <summary>In Havana.</summary>
	string CamoSpecificLayerName { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CrosshairIds { get; set; }
	/// <summary>In Havana.</summary>
	string CrosshairLayerName { get; set; }
	/// <summary>In Havana.</summary>
	IStatBarInfo Damage { get; set; }
	/// <summary>In Havana.</summary>
	string DescriptionLargeLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string DescriptionLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string DescriptionSDLayerName { get; set; }
	/// <summary>In Havana.</summary>
	bool DescriptionVisibilityLinkedToIcon { get; set; }
	/// <summary>In Havana.</summary>
	string GoodCopLayerName { get; set; }
	/// <summary>In Havana.</summary>
	bool HideWhenColorPickerActive { get; set; }
	/// <summary>In Havana.</summary>
	string IconLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string IncompatibleLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string KitSpecificLayerName { get; set; }
	/// <summary>In Havana.</summary>
	IStatBarInfo Range { get; set; }
	/// <summary>In Havana.</summary>
	IStatBarInfo Stability { get; set; }
	/// <summary>In Havana.</summary>
	string StatsLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string WeaponOnlyStatsLayerName { get; set; }
}
