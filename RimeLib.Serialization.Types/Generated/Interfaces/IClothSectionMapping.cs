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

/// <summary>ClothSectionMapping, in Warsaw.</summary>
public interface IClothSectionMapping : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string ClothMeshName { get; set; }
	/// <summary>In Warsaw.</summary>
	uint LodIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> SubsetIds { get; set; }
}
