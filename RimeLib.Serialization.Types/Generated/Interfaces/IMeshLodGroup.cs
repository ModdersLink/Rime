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

/// <summary>MeshLodGroup, in Havana, Venice, Warsaw.</summary>
public interface IMeshLodGroup : IAsset
{
	float CullScreenArea { get; set; }
	float Lod1Distance { get; set; }
	float Lod2Distance { get; set; }
	float Lod3Distance { get; set; }
	float Lod4Distance { get; set; }
	float Lod5Distance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Lod6Distance { get; set; }
	/// <summary>In Havana.</summary>
	int MultiPlayerStartLodIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string RuntimeShortName { get; set; }
	float ShadowDistance { get; set; }
}
