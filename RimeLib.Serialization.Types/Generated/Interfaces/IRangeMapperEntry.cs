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

/// <summary>RangeMapperEntry, in Havana, Warsaw.</summary>
public interface IRangeMapperEntry : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float OutputValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RangeEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RangeStart { get; set; }
}
