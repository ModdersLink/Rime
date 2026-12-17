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

/// <summary>AtlasTextureAsset, in Havana, Warsaw.</summary>
public interface IAtlasTextureAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	int AnimationColumnCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int AnimationFrameCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef Resource { get; set; }
}
