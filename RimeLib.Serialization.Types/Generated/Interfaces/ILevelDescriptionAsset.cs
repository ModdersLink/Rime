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

/// <summary>LevelDescriptionAsset, in Havana, Venice, Warsaw.</summary>
public interface ILevelDescriptionAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<ILevelBundleLoad> Bundles { get; set; }
	List<ILevelDescriptionInclusionCategory> Categories { get; set; }
	ILevelDescription Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GUID LevelGuid { get; set; }
	string LevelName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> SuperBundles { get; set; }
	/// <summary>In Havana.</summary>
	uint TextureSkipMipLevelUID { get; set; }
}
