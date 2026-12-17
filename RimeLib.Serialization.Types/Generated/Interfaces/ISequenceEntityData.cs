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

/// <summary>SequenceEntityData, in Havana, Venice, Warsaw.</summary>
public interface ISequenceEntityData : IEntityData
{
	bool AutoPlayFirstFrame { get; set; }
	bool AutoStart { get; set; }
	UpdatePass ClientUpdatePass { get; set; }
	RefArray<ICustomSequenceTrackData> CustomSequenceTracks { get; set; }
	List<ISequenceEventData> Events { get; set; }
	float ExternalTime { get; set; }
	bool Looping { get; set; }
	/// <summary>In Havana.</summary>
	bool PauseOnRestore { get; set; }
	bool PlayInReverse { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PlaybackSpeed { get; set; }
	RefArray<IPropertyTrackData> PropertyTracks { get; set; }
	Realm Realm { get; set; }
	int SequenceLength { get; set; }
	int SequenceStartTime { get; set; }
	UpdatePass ServerUpdatePass { get; set; }
}
