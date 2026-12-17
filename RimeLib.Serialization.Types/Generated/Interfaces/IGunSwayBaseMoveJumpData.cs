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

/// <summary>GunSwayBaseMoveJumpData, in Havana, Venice, Warsaw.</summary>
public interface IGunSwayBaseMoveJumpData : IEbxSerializable
{
	IGunSwayDispersionData BaseValue { get; set; }
	IGunSwayLagData GunSwayLag { get; set; }
	IGunSwayDispersionData Jumping { get; set; }
	IGunSwayDispersionData Moving { get; set; }
	IGunSwayRecoilData Recoil { get; set; }
	IGunSwayDispersionData Sprinting { get; set; }
	IGunSwayDispersionData VaultingMediumObject { get; set; }
	IGunSwayDispersionData VaultingSmallObject { get; set; }
}
