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

/// <summary>UIHavanaMinimapObjectiveWidgetData, in Havana.</summary>
public interface IUIHavanaMinimapObjectiveWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	bool AutoRefreshObjectives { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaBigObjectiveDisplayData BigObjectiveData { get; set; }
	/// <summary>In Havana.</summary>
	bool BigObjectiveDisplayEnabled { get; set; }
	/// <summary>In Havana.</summary>
	float SheenDuration { get; set; }
	/// <summary>In Havana.</summary>
	string SheenTextureId { get; set; }
}
