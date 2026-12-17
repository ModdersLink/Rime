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

/// <summary>PoseTrackKeyframe, in Warsaw.</summary>
public interface IPoseTrackKeyframe : ITimelineKeyframeData
{
	/// <summary>In Warsaw.</summary>
	float DurationOverride { get; set; }
	/// <summary>In Warsaw.</summary>
	float Time { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPoseTransitionBase> TransitionOverride { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPoseDefinition> TransitionTo { get; set; }
}
