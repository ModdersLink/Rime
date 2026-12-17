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

/// <summary>MixGroupPropertyValue, in Havana, Venice, Warsaw.</summary>
public interface IMixGroupPropertyValue : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool Controlled { get; set; }
	uint Property { get; set; }
	float Value { get; set; }
}
