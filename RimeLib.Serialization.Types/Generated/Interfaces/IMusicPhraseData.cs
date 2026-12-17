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

/// <summary>MusicPhraseData, in Havana, Warsaw.</summary>
public interface IMusicPhraseData : IMusicStreamableData
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicStreamableData> Playables { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicFadeData> RangeFade { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RestartIfAlreadyPlaying { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicParameterData> SelectionParameter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	MusicPhraseSelectionType SelectionType { get; set; }
}
