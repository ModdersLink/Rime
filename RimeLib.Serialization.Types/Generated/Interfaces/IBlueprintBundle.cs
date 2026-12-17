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

/// <summary>BlueprintBundle, in Havana, Venice, Warsaw.</summary>
public interface IBlueprintBundle : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AddBlueprintToNetworkRegistry { get; set; }
	CtrRef<IBlueprint> Blueprint { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IRegistryContainer> RegistryContainer { get; set; }
}
