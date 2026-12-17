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

/// <summary>UIHavanaSPObjectiveWidgetData, in Havana.</summary>
public interface IUIHavanaSPObjectiveWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IUIHavanaBigObjectiveDisplayData BigObjectiveData { get; set; }
	/// <summary>In Havana.</summary>
	bool BigObjectiveDisplayEnabled { get; set; }
	/// <summary>In Havana.</summary>
	string CheckmarkTextureId { get; set; }
	/// <summary>In Havana.</summary>
	float CompletedDisplayTime { get; set; }
	/// <summary>In Havana.</summary>
	string EmptyCheckboxTextureId { get; set; }
	/// <summary>In Havana.</summary>
	ObjectiveFiltering Filtering { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FontStyle { get; set; }
	/// <summary>In Havana.</summary>
	bool GrowListDownward { get; set; }
	/// <summary>In Havana.</summary>
	float IndentSize { get; set; }
	/// <summary>In Havana.</summary>
	float SheenDurationSec { get; set; }
	/// <summary>In Havana.</summary>
	string SheenTextureId { get; set; }
	/// <summary>In Havana.</summary>
	bool SmallObjectiveDisplayEnabled { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment SmallTextHorizontalAlignment { get; set; }
}
