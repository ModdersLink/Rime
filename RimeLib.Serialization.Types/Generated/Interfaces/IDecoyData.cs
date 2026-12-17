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

/// <summary>DecoyData, in Havana.</summary>
public interface IDecoyData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	int DecoyCount { get; set; }
	/// <summary>In Havana.</summary>
	float DelayBeforeDecoy { get; set; }
	/// <summary>In Havana.</summary>
	float FiringDuration { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDecoyRange { get; set; }
	/// <summary>In Havana.</summary>
	float MaxMovementSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float MaxTurningSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float MoveCycleLength { get; set; }
	/// <summary>In Havana.</summary>
	float MoveCycleVariation { get; set; }
	/// <summary>In Havana.</summary>
	float MovementDuration { get; set; }
	/// <summary>In Havana.</summary>
	float SpotCycleLength { get; set; }
	/// <summary>In Havana.</summary>
	float SpotCycleVariation { get; set; }
	/// <summary>In Havana.</summary>
	float SpottedDuration { get; set; }
}
