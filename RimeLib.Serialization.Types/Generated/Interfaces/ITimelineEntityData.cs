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

/// <summary>TimelineEntityData, in Havana, Warsaw.</summary>
public interface ITimelineEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowAnimationCarryForward { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoInitConnectedProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoPlay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UpdatePass ClientUpdatePass { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndTime { get; set; }
	/// <summary>In Havana.</summary>
	float ExternalAudioTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Infinite { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InitTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JumpTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Looping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PlaybackRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ResetOnFinished { get; set; }
	/// <summary>In Havana.</summary>
	bool ResetTimeOnStarted { get; set; }
	/// <summary>In Havana.</summary>
	TimelineFramerate RuntimeFramerate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UpdatePass ServerUpdatePass { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITimelineData> TimelineData { get; set; }
}
