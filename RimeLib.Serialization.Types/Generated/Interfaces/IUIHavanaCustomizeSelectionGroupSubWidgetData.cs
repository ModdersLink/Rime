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

/// <summary>UIHavanaCustomizeSelectionGroupSubWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeSelectionGroupSubWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundStyle { get; set; }
	/// <summary>In Havana.</summary>
	float IconDisabledAlpha { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelStyle { get; set; }
	/// <summary>In Havana.</summary>
	IIconColorTint NewContentIconTint { get; set; }
	/// <summary>In Havana.</summary>
	List<IInputActionInfo> SelectInputActions { get; set; }
	/// <summary>In Havana.</summary>
	string SelectString { get; set; }
}
