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

/// <summary>Animated1pOnlyWeaponBinding, in Havana, Venice, Warsaw.</summary>
public interface IAnimated1pOnlyWeaponBinding : IEbxSerializable
{
	IAntRef CameraFreeWeight { get; set; }
	IAntRef Deploy1P { get; set; }
	IAntRef HideWeapon1p { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ReputationZoomInSpeed { get; set; }
	IAntRef UndeployFinished { get; set; }
}
