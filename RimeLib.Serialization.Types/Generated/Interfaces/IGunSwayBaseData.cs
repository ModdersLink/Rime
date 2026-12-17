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

/// <summary>GunSwayBaseData, in Venice, Warsaw.</summary>
public interface IGunSwayBaseData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	IGunSwayDispersionData BaseValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IGunSwayLagData GunSwayLag { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IGunSwayRecoilData Recoil { get; set; }
}
