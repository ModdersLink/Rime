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

/// <summary>CommanderLevelData, in Havana.</summary>
public interface ICommanderLevelData : IDataContainer
{
	/// <summary>In Havana.</summary>
	List<int> ExcludedSubroutines { get; set; }
	/// <summary>In Havana.</summary>
	bool IsTopDownCameraEnabled { get; set; }
	/// <summary>In Havana.</summary>
	float SubroutineScaleFactor { get; set; }
}
