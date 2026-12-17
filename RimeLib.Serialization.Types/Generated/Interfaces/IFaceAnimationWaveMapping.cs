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

/// <summary>FaceAnimationWaveMapping, in Havana, Venice, Warsaw.</summary>
public interface IFaceAnimationWaveMapping : IEbxSerializable
{
	int AntEnumValue { get; set; }
	/// <summary>In Havana.</summary>
	byte VariationIndex { get; set; }
	int WaveNameHash { get; set; }
}
