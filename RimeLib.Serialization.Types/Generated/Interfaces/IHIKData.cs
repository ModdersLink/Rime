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

/// <summary>HIKData, in Venice, Warsaw.</summary>
public interface IHIKData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float Pull { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ReachR { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ReachT { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Resist { get; set; }
}
