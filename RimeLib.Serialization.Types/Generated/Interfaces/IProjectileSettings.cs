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

/// <summary>ProjectileSettings, in Havana, Warsaw.</summary>
public interface IProjectileSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool Charge { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsContinuous { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Lower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaximumInterval { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumInterval { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Upper { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ValidAgainst ValidAgainst { get; set; }
}
