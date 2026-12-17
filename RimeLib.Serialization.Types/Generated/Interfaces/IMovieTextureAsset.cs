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

/// <summary>MovieTextureAsset, in Havana, Venice, Warsaw.</summary>
public interface IMovieTextureAsset : IAsset
{
	GUID ChunkGuid { get; set; }
	uint ChunkSize { get; set; }
	bool HasLocalizedAudioTracks { get; set; }
	bool OverrideBackgroundMusic { get; set; }
	GUID SubtitleChunkGuid { get; set; }
	uint SubtitleChunkSize { get; set; }
}
