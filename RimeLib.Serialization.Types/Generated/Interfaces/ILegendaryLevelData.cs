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

/// <summary>LegendaryLevelData, in Havana.</summary>
public interface ILegendaryLevelData : IDataContainer
{
	/// <summary>In Havana.</summary>
	string IconName { get; set; }
	/// <summary>In Havana.</summary>
	string ImageName { get; set; }
	/// <summary>In Havana.</summary>
	string LegendaryName { get; set; }
	/// <summary>In Havana.</summary>
	int LegendaryNumber { get; set; }
}
