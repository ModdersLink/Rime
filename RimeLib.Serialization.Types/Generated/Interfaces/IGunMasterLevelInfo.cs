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

/// <summary>GunMasterLevelInfo, in Venice, Warsaw.</summary>
public interface IGunMasterLevelInfo : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ICustomizeSoldierData> CustomizeData { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int KillsNeeded { get; set; }
}
