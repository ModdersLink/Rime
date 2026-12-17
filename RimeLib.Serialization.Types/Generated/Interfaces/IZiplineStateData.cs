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

/// <summary>ZiplineStateData, in Havana.</summary>
public interface IZiplineStateData : ICharacterStateData
{
	/// <summary>In Havana.</summary>
	float AccFactor { get; set; }
	/// <summary>In Havana.</summary>
	float CollisionTestStartDelay { get; set; }
	/// <summary>In Havana.</summary>
	float ExitDistance { get; set; }
	/// <summary>In Havana.</summary>
	float ExitSpeedModifier { get; set; }
	/// <summary>In Havana.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float MinSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float ZiplineStartDelay { get; set; }
}
