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

/// <summary>RepositionFireSettings, in Havana.</summary>
public interface IRepositionFireSettings : IDataContainer
{
	/// <summary>In Havana.</summary>
	bool AllowBackingUp { get; set; }
	/// <summary>In Havana.</summary>
	float ChargeExcludeTime { get; set; }
	/// <summary>In Havana.</summary>
	float CoverExcludeTime { get; set; }
	/// <summary>In Havana.</summary>
	float LostVisibilityTimeout { get; set; }
	/// <summary>In Havana.</summary>
	float MaxExcludeTime { get; set; }
	/// <summary>In Havana.</summary>
	float MaxTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinExcludeTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinMoveDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinSeparationDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinTime { get; set; }
	/// <summary>In Havana.</summary>
	float RetryOnFailureTime { get; set; }
	/// <summary>In Havana.</summary>
	float SidestepExcludeTime { get; set; }
}
