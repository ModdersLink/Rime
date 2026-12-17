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

/// <summary>GunSwayBaseMoveData, in Havana, Venice, Warsaw.</summary>
public interface IGunSwayBaseMoveData : IEbxSerializable
{
	IGunSwayDispersionData BaseValue { get; set; }
	IGunSwayLagData GunSwayLag { get; set; }
	IGunSwayDispersionData Moving { get; set; }
	IGunSwayRecoilData Recoil { get; set; }
}
