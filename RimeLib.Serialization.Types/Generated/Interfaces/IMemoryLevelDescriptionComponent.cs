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

/// <summary>MemoryLevelDescriptionComponent, in Havana, Venice, Warsaw.</summary>
public interface IMemoryLevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt EmitterBaseAtlasHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt EmitterBaseAtlasMipmapCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt EmitterBaseAtlasWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt EmitterNormalAtlasHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt EmitterNormalAtlasMipmapCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt EmitterNormalAtlasWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	int MeshPoolSizeGen4a { get; set; }
	/// <summary>In Warsaw.</summary>
	int MeshPoolSizeGen4b { get; set; }
	/// <summary>In Warsaw.</summary>
	IQualityScalableInt MeshPoolSizePC { get; set; }
	int MeshPoolSizePs3 { get; set; }
	int MeshPoolSizePs3Cell { get; set; }
	int MeshPoolSizeXenon { get; set; }
	int TexturePoolSize { get; set; }
	/// <summary>In Warsaw.</summary>
	int TexturePoolSizeGen4a { get; set; }
	/// <summary>In Warsaw.</summary>
	int TexturePoolSizeGen4b { get; set; }
	int TexturePoolSizePs3 { get; set; }
	int TexturePoolSizeXenon { get; set; }
}
