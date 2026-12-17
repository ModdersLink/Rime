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

/// <summary>ANTClipKeyframe, in Havana, Warsaw.</summary>
public interface IANTClipKeyframe : ITimelineKeyframeData
{
	/// <summary>In Havana, Warsaw.</summary>
	float ClipCycleStartOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ANTClipEndRule ClipEndRule { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ClipEndTrim { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ClipStartTrim { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ClipTimeScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef Controller { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Length { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Time { get; set; }
}
