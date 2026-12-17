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

/// <summary>UIHavanaDeployKitInfoWidgetData, in Havana.</summary>
public interface IUIHavanaDeployKitInfoWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrder { get; set; }
	/// <summary>In Havana.</summary>
	List<IInputActionInfo> CycleLoadoutInputActions { get; set; }
}
