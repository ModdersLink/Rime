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

/// <summary>Distances, in Havana, Warsaw.</summary>
public interface IDistances : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float Max { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Min { get; set; }
}
