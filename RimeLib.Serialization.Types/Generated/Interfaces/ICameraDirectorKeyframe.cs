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

/// <summary>CameraDirectorKeyframe, in Havana, Warsaw.</summary>
public interface ICameraDirectorKeyframe : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICameraTrackBaseData> CameraTrack { get; set; }
	/// <summary>In Warsaw.</summary>
	float Length { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICameraDirectorTrackData> ParentDirectorTrack { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Time { get; set; }
}
