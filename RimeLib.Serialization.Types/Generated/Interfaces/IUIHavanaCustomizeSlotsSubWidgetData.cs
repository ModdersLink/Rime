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

/// <summary>UIHavanaCustomizeSlotsSubWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeSlotsSubWidgetData : IUIHavanaCustomizeSelectionGroupSubWidgetData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundInactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundSelectedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBGInactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBGStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconSelectedBGStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor InactiveIconColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor InactiveTentativeChangeColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelInactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelSelectedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SlotNameInactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SlotNameStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SlotSelectedNameStyle { get; set; }
}
