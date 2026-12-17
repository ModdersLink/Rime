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

/// <summary>ForceCustomizeLoadoutNameData, in Havana.</summary>
public interface IForceCustomizeLoadoutNameData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	TeamId Faction { get; set; }
	/// <summary>In Havana.</summary>
	ForceUnlockKitId Kit { get; set; }
	/// <summary>In Havana.</summary>
	List<string> Names { get; set; }
	/// <summary>In Havana.</summary>
	ForceUnlockProfileId Profile { get; set; }
}
