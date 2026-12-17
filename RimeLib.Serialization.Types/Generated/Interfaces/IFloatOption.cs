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

/// <summary>FloatOption, in Venice, Warsaw.</summary>
public interface IFloatOption : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float Max { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Min { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Step { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Value { get; set; }
}
