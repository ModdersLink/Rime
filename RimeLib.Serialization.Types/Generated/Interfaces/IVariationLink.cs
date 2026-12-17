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

/// <summary>VariationLink, in Warsaw.</summary>
public interface IVariationLink : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint ObjectVariationHash { get; set; }
	/// <summary>In Warsaw.</summary>
	ulong VariationKey { get; set; }
}
