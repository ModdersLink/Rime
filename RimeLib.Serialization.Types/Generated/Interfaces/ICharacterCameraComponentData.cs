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

/// <summary>CharacterCameraComponentData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterCameraComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	string CameraBoneName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CharacterCameraForwardAxis CameraForwardAxis { get; set; }
	RefArray<ITargetCameraData> Cameras { get; set; }
}
