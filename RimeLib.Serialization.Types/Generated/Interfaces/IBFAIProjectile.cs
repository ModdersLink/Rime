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

/// <summary>BFAIProjectile, in Havana, Warsaw.</summary>
public interface IBFAIProjectile : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	BFAIProjectileCurveType Curve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IDispersion Dispersion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ILinearTime Maximum { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ILinearTime Minimum { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IProjectileBlueprint> Projectile { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoundAsset> Sound { get; set; }
}
