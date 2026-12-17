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

/// <summary>UIHavanaCustomizeSelectionGroupWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeSelectionGroupWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	int ActiveWidgetId { get; set; }
	/// <summary>In Havana.</summary>
	List<IInputActionInfo> CancelInputActions { get; set; }
	/// <summary>In Havana.</summary>
	float MaskWidthAnimFactor { get; set; }
	/// <summary>In Havana.</summary>
	List<IInputActionInfo> NavigationDownInputActions { get; set; }
	/// <summary>In Havana.</summary>
	List<IInputActionInfo> NavigationUpInputActions { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SPBadSubWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SPGoodSubWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SubWidgetTemplate { get; set; }
}
