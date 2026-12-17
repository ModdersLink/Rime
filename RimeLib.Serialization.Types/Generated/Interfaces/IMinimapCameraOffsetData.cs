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

/// <summary>MinimapCameraOffsetData, in Venice.</summary>
public interface IMinimapCameraOffsetData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float CameraFov { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 Position { get; set; }
}
