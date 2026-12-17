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

/// <summary>VoiceOverLanguageRoot, in Venice, Warsaw.</summary>
public interface IVoiceOverLanguageRoot : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAudioLanguage> Language { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Path { get; set; }
}
