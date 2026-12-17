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

/// <summary>StanceFilterComponentData, in Havana, Venice, Warsaw.</summary>
public interface IStanceFilterComponentData : IComponentData
{
	List<IActionSuppressor> ActionsToFilter { get; set; }
	bool FilterSpecificActions { get; set; }
	float StanceChangeTime { get; set; }
	bool UndoParentStanceFilter { get; set; }
	List<int> ValidStances { get; set; }
}
