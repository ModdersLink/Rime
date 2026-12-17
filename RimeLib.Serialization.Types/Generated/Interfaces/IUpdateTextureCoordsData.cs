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

/// <summary>UpdateTextureCoordsData, in Havana, Venice, Warsaw.</summary>
public interface IUpdateTextureCoordsData : IProcessorData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAtlasTextureAsset> BaseTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAtlasTextureAsset> NormalTexture { get; set; }
	/// <summary>In Venice.</summary>
	float TextureBlendValue { get; set; }
	/// <summary>In Venice.</summary>
	IEmitterTextureInfo TextureInfo1 { get; set; }
}
