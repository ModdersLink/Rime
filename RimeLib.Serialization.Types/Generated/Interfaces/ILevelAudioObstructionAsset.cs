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

/// <summary>LevelAudioObstructionAsset, in Venice.</summary>
public interface ILevelAudioObstructionAsset : IAsset
{
	/// <summary>In Venice.</summary>
	float FrequencySlewRate { get; set; }
	/// <summary>In Venice.</summary>
	float GainSlewRate { get; set; }
	/// <summary>In Venice.</summary>
	List<IAudioObstructionMaterialInfo> MaterialMap { get; set; }
	/// <summary>In Venice.</summary>
	float MaxRaycastDistanceSquared { get; set; }
}
