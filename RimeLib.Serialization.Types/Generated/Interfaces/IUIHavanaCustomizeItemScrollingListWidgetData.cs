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

/// <summary>UIHavanaCustomizeItemScrollingListWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeItemScrollingListWidgetData : IUIHavanaCustomizeSelectionGroupWidgetData
{
	/// <summary>In Havana.</summary>
	float ItemsScrollbarMargin { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ItemsScrollbarStyle { get; set; }
	/// <summary>In Havana.</summary>
	float ItemsScrollbarWidth { get; set; }
	/// <summary>In Havana.</summary>
	List<IInputActionInfo> NextCategoryInputActions { get; set; }
	/// <summary>In Havana.</summary>
	List<IInputActionInfo> PreviousCategoryInputActions { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SubWidgetCategoryLabelTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SubWidgetCategoryTemplate { get; set; }
}
