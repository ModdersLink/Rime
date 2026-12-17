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

/// <summary>CameraDirectorTrackBaseData, in Havana.</summary>
public interface ICameraDirectorTrackBaseData : ITimelineTrackData
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Children { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PostTimelineCamera { get; set; }
}
