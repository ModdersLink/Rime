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

/// <summary>SoundWaveVariationSegment, in Havana, Venice, Warsaw.</summary>
public interface ISoundWaveVariationSegment : IEbxSerializable
{
	uint SamplesOffset { get; set; }
	uint SeekTableOffset { get; set; }
	float SegmentLength { get; set; }
}
