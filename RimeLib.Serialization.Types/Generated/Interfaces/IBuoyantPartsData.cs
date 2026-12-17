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

/// <summary>BuoyantPartsData, in Havana, Warsaw.</summary>
public interface IBuoyantPartsData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float Buoyancy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	BuoyantParts PartName { get; set; }
}
