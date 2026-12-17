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

/// <summary>BFSensingParameterEntityData, in Havana, Warsaw.</summary>
public interface IBFSensingParameterEntityData : IBFParameterEntityData
{
	/// <summary>In Havana.</summary>
	float HearingRangeOverride { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IncludeTerrain { get; set; }
	/// <summary>In Havana.</summary>
	float VisionRangeOverride { get; set; }
}
