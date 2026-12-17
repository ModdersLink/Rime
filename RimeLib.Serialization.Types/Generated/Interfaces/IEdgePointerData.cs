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

/// <summary>EdgePointerData, in Venice.</summary>
public interface IEdgePointerData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float NegativeXLimit { get; set; }
	/// <summary>In Venice.</summary>
	float NegativeYLimit { get; set; }
	/// <summary>In Venice.</summary>
	float PositiveXLimit { get; set; }
	/// <summary>In Venice.</summary>
	float PositiveYLimit { get; set; }
}
