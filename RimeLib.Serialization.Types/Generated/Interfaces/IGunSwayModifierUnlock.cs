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

/// <summary>GunSwayModifierUnlock, in Havana, Warsaw.</summary>
public interface IGunSwayModifierUnlock : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IGunSwayModifierData> Modifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID UnlockAssetGuid { get; set; }
}
