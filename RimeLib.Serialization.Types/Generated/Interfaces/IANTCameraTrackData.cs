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

/// <summary>ANTCameraTrackData, in Warsaw.</summary>
public interface IANTCameraTrackData : IEntityTrackData
{
	/// <summary>In Warsaw.</summary>
	string DOFBoneName { get; set; }
	/// <summary>In Warsaw.</summary>
	string FOVBoneName { get; set; }
	/// <summary>In Warsaw.</summary>
	string TransformBoneName { get; set; }
}
