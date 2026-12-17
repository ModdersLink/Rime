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

/// <summary>Dispersion, in Havana, Warsaw.</summary>
public interface IDispersion : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float MaximumHorizontal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaximumVertical { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumHorizontal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumVertical { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ScaleWithDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScalingDistance { get; set; }
}
