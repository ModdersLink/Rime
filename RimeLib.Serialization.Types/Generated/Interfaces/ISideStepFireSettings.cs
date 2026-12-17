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

/// <summary>SideStepFireSettings, in Havana.</summary>
public interface ISideStepFireSettings : IDataContainer
{
	/// <summary>In Havana.</summary>
	float MaxExcludeTime { get; set; }
	/// <summary>In Havana.</summary>
	float MaxMoveDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MaxTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinExcludeTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinMoveDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinTime { get; set; }
	/// <summary>In Havana.</summary>
	float RetryOnFailureTime { get; set; }
}
