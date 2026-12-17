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

/// <summary>FilmGrainComponentData, in Havana, Venice, Warsaw.</summary>
public interface IFilmGrainComponentData : IComponentData
{
	Vec3 ColorScale { get; set; }
	bool Enable { get; set; }
	bool LinearFilteringEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	bool RandomEnable { get; set; }
	Realm Realm { get; set; }
	CtrRef<ITextureAsset> Texture { get; set; }
	Vec2 TextureScale { get; set; }
}
