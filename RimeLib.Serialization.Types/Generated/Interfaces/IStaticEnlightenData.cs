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

/// <summary>StaticEnlightenData, in Havana, Venice, Warsaw.</summary>
public interface IStaticEnlightenData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ChromaCompressionEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CubeMapsGen3Enable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef DatabaseResource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ITextureAsset> StaticCubeMapTextures { get; set; }
	CtrRef<ITextureAsset> StaticDirectionTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool StaticGen4Enable { get; set; }
	CtrRef<ITextureAsset> StaticIrradianceChromaTexture { get; set; }
	CtrRef<ITextureAsset> StaticIrradianceLumaTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TextureCompressionEnable { get; set; }
}
