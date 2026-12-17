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

/// <summary>SpecialMoveVaultStateCriteria, in Venice, Warsaw.</summary>
public interface ISpecialMoveVaultStateCriteria : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float DistToObject { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DistToObjectTolerance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightOfObject { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightOfObjectTolerance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LengthOfObject { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LengthOfObjectTolerance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISpecialMoveStateData SpecialMoveState { get; set; }
}
