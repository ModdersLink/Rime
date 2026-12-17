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

/// <summary>CameraTrackData, in Havana, Warsaw.</summary>
public interface ICameraTrackData : ICameraTrackBaseData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> FovTrack { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ILayeredTransformTrackData> LayeredTransformTrack { get; set; }
}
