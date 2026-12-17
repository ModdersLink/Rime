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

/// <summary>HudImpactData, in Venice, Warsaw.</summary>
public interface IHudImpactData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxHealth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxTimeVisible { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinHealth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinTimeVisible { get; set; }
}
