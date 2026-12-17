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

/// <summary>ClothBoneTableEntry, in Warsaw.</summary>
public interface IClothBoneTableEntry : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string BoneName { get; set; }
	/// <summary>In Warsaw.</summary>
	uint TransformIndex { get; set; }
}
