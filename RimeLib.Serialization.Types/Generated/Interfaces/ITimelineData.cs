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

/// <summary>TimelineData, in Havana, Warsaw.</summary>
public interface ITimelineData : ITimelineTrackData
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ITimelineTrackData> Children { get; set; }
}
