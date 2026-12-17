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

/// <summary>UIResourceTableEntry, in Havana, Warsaw.</summary>
public interface IUIResourceTableEntry : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	uint Hash { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef Resource { get; set; }
}
