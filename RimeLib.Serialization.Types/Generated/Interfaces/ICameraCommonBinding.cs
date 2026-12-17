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

/// <summary>CameraCommonBinding, in Havana, Warsaw.</summary>
public interface ICameraCommonBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef AnimatedCameraBlendTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef FirstPersonCameraHeight { get; set; }
}
