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

/// <summary>VoiceOverManuscriptLanguageColumns, in Venice, Warsaw.</summary>
public interface IVoiceOverManuscriptLanguageColumns : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAudioLanguage> Language { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string SubtitleOffsetColumn { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string TextColumn { get; set; }
}
