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

/// <summary>UIGeoLongitude, in Venice, Warsaw.</summary>
public interface IUIGeoLongitude : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	int Degrees { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Minuites { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Seconds { get; set; }
}
