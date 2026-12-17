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

/// <summary>NetworkReplayKeyframe, in Warsaw.</summary>
public interface INetworkReplayKeyframe : ITimelineKeyframeData
{
	/// <summary>In Warsaw.</summary>
	string CaptureName { get; set; }
	/// <summary>In Warsaw.</summary>
	float EndTrim { get; set; }
	/// <summary>In Warsaw.</summary>
	float Length { get; set; }
	/// <summary>In Warsaw.</summary>
	float StartTrim { get; set; }
	/// <summary>In Warsaw.</summary>
	float Time { get; set; }
}
