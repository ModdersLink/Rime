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

/// <summary>VoiceOverManuscriptAsset, in Venice, Warsaw.</summary>
public interface IVoiceOverManuscriptAsset : IAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	bool AllowDelete { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string CharacterColumn { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableSubtitles { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string FileNameColumn { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int FirstContentRow { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool KeepPath { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<IVoiceOverManuscriptLanguageColumns> LanguageColumns { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IVoiceOverLanguageRoot> Languages { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAudioLanguage> MasterLanguage { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	VoiceOverWaveNameTranslation NameTranslation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string OutputPath { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string PathColumn { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string SheetName { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IStreamPoolAsset> StreamPool { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string StringIdColumn { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string StringIdPrefix { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StringIdUpperCase { get; set; }
	/// <summary>In Warsaw.</summary>
	uint VariationUnderscoreCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string VoiceColumn { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string WaveAssetStatusColumn { get; set; }
}
