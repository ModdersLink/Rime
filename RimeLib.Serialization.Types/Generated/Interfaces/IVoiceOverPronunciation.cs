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

/// <summary>VoiceOverPronunciation, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverPronunciation : IDataContainer
{
	string Name { get; set; }
	CtrRef<IAudioLanguage> PrimaryLanguage { get; set; }
	VoiceOverPronunciationFallback SecondaryFallback { get; set; }
	CtrRef<IAudioLanguage> SecondaryLanguage { get; set; }
}
