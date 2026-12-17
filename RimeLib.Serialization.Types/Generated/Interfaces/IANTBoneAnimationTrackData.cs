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

/// <summary>ANTBoneAnimationTrackData, in Havana.</summary>
public interface IANTBoneAnimationTrackData : ITimelineTrackData
{
	/// <summary>In Havana.</summary>
	IAntRef Actor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AntControlTrack { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> BoneTracks { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LayeredTransformTrack { get; set; }
}
