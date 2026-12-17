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

/// <summary>ANTAnimatableCameraTrackData, in Havana.</summary>
public interface IANTAnimatableCameraTrackData : ICameraTrackBaseData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AntControlTrack { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef CameraActor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LayeredTransformTrack { get; set; }
}
