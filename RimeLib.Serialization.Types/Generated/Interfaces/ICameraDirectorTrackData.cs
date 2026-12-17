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

/// <summary>CameraDirectorTrackData, in Havana, Warsaw.</summary>
public interface ICameraDirectorTrackData : ITimelineTrackData
{
	/// <summary>In Warsaw, Havana.</summary>
	RefArray<ITimelineTrackData> Children { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ICameraDirectorKeyframe> Keyframes { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	CtrRef<ICameraTrackBaseData> PostTimelineCamera { get; set; }
}
