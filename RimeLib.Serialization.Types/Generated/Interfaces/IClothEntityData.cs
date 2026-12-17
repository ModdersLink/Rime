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

/// <summary>ClothEntityData, in Warsaw.</summary>
public interface IClothEntityData : IGameComponentEntityData
{
	/// <summary>In Warsaw.</summary>
	bool CharacterLightingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IClothAsset> Cloth { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IMeshAsset> Mesh { get; set; }
}
