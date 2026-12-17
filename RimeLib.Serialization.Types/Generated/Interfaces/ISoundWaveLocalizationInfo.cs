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

/// <summary>SoundWaveLocalizationInfo, in Havana, Venice, Warsaw.</summary>
public interface ISoundWaveLocalizationInfo : IEbxSerializable
{
	ushort FirstVariationIndex { get; set; }
	CtrRef<IAudioLanguage> Language { get; set; }
	ushort VariationCount { get; set; }
}
