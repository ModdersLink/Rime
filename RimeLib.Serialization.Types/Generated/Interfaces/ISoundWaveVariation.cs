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

/// <summary>SoundWaveVariation, in Venice, Warsaw.</summary>
public interface ISoundWaveVariation : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	byte ChunkIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	byte FirstLoopSegmentIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	byte LastLoopSegmentIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	uint PersistentDataSize { get; set; }
	/// <summary>In Venice.</summary>
	uint SeekTablesSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISoundWaveVariationSegment> Segments { get; set; }
	/// <summary>In Venice.</summary>
	sbyte SignedChunkIndex { get; set; }
	/// <summary>In Venice.</summary>
	sbyte SignedFirstLoopSegmentIndex { get; set; }
	/// <summary>In Venice.</summary>
	sbyte SignedLastLoopSegmentIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISoundWaveSubtitle> Subtitles { get; set; }
}
