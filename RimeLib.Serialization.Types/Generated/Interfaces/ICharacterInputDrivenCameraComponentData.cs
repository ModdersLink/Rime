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

/// <summary>CharacterInputDrivenCameraComponentData, in Warsaw.</summary>
public interface ICharacterInputDrivenCameraComponentData : ICharacterCameraComponentData, IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	IAimingConstraintsData AimingConstraints { get; set; }
}
