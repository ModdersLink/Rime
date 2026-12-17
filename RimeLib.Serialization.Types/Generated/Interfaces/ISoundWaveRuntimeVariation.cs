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

/// <summary>SoundWaveRuntimeVariation, in Havana, Warsaw.</summary>
public interface ISoundWaveRuntimeVariation : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	byte ChunkIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte FirstLoopSegmentIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ushort FirstSegmentIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte FirstSubtitleIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte LastLoopSegmentIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint PersistentDataSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte SegmentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte SubtitleCount { get; set; }
}
