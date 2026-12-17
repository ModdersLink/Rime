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

/// <summary>TextureAssetUnlockPartData, in Venice, Warsaw.</summary>
public interface ITextureAssetUnlockPartData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> Texture { get; set; }
}
