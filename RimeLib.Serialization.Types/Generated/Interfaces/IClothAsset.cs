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

/// <summary>ClothAsset, in Warsaw.</summary>
public interface IClothAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	List<IClothBoneTableEntry> BoneTable { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> DisplayBufferIndices { get; set; }
	/// <summary>In Warsaw.</summary>
	ResourceRef HavokClothResource { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IClothSectionMapping> MeshSectionMappings { get; set; }
	/// <summary>In Warsaw.</summary>
	IClothStatesSetup StatesSetup { get; set; }
}
