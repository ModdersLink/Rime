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

/// <summary>GunMasterWeaponsPreset, in Venice, Warsaw.</summary>
public interface IGunMasterWeaponsPreset : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	List<IGunMasterLevelInfo> GunMasterLevelInfos { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ICustomizeSoldierData> LevelOverrides { get; set; }
}
