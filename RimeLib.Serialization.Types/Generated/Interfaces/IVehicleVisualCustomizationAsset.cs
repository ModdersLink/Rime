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

/// <summary>VehicleVisualCustomizationAsset, in Venice, Warsaw.</summary>
public interface IVehicleVisualCustomizationAsset : IAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ITextUnlockPartData> TextUnlockParts { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IShaderTextureUnlockPartCollection> TextureUnlockPartCollections { get; set; }
}
