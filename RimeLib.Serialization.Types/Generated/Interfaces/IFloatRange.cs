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

/// <summary>FloatRange, in Venice.</summary>
public interface IFloatRange : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float Max { get; set; }
	/// <summary>In Venice.</summary>
	float Min { get; set; }
}
