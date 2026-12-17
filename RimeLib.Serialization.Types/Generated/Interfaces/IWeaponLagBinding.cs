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

/// <summary>WeaponLagBinding, in Havana, Venice, Warsaw.</summary>
public interface IWeaponLagBinding : IEbxSerializable
{
	IAntRef EntityPitch { get; set; }
	IAntRef EntityYaw { get; set; }
	IAntRef PitchResult { get; set; }
	IAntRef RollResult { get; set; }
	IAntRef YawResult { get; set; }
}
