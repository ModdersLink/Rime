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

/// <summary>SquadItemSupportSettings, in Havana.</summary>
public interface ISquadItemSupportSettings : IDataContainer
{
	/// <summary>In Havana.</summary>
	float MaxDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MaxExcludeTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinExcludeTime { get; set; }
}
