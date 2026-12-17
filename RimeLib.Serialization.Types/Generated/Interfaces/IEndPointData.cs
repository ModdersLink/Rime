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

/// <summary>EndPointData, in Venice, Warsaw.</summary>
public interface IEndPointData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float EndDamping { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Pos { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpringAcceleration { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpringDamping { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpringLength { get; set; }
}
