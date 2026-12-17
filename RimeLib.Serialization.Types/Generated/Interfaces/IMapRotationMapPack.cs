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

/// <summary>MapRotationMapPack, in Havana.</summary>
public interface IMapRotationMapPack : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	string Identifier { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Maps { get; set; }
	/// <summary>In Havana.</summary>
	List<string> RequiredLicenses { get; set; }
	/// <summary>In Havana.</summary>
	uint RequiredModMask { get; set; }
	/// <summary>In Havana.</summary>
	List<string> RequiredMods { get; set; }
}
