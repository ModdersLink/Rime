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

/// <summary>SoundWaveAsset, in Havana, Venice, Warsaw.</summary>
public interface ISoundWaveAsset : ISoundDataAsset
{
	List<ISoundWaveLocalizationInfo> Localization { get; set; }
	bool PreferAvailableVariations { get; set; }
	/// <summary>In Havana.</summary>
	bool RandomPersistentVariations { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ISoundWaveRuntimeVariation> RuntimeVariations { get; set; }
	bool Seekable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ISoundWaveVariationSegment> Segments { get; set; }
	SoundWaveVariationSelection Selection { get; set; }
	CtrRef<IStreamPoolAsset> StreamPool { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte StreamingMode { get; set; }
	/// <summary>In Havana.</summary>
	byte SubtitlePriority { get; set; }
	List<string> SubtitleStringIds { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ISoundWaveSubtitle> Subtitles { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<ISoundWaveVariation> Variations { get; set; }
}
