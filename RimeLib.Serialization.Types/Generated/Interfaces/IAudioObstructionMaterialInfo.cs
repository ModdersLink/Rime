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

/// <summary>AudioObstructionMaterialInfo, in Venice.</summary>
public interface IAudioObstructionMaterialInfo : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float GainReduction { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMaterialContainerPair> Material { get; set; }
	/// <summary>In Venice.</summary>
	float ObstructionFrequency { get; set; }
}
