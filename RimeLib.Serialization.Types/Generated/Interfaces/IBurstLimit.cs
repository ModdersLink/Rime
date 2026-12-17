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

/// <summary>BurstLimit, in Venice.</summary>
public interface IBurstLimit : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	int Max { get; set; }
	/// <summary>In Venice.</summary>
	int Min { get; set; }
}
