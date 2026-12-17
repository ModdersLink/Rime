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

/// <summary>EmitterSystemAsset, in Venice.</summary>
public interface IEmitterSystemAsset : IAsset
{
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> BaseAtlasTexture { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> NormalAtlasTexture { get; set; }
	/// <summary>In Venice.</summary>
	List<IEmitterTextureAtlasInfo> TextureInfos { get; set; }
}
