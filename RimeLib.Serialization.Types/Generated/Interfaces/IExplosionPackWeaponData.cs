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

/// <summary>ExplosionPackWeaponData, in Havana.</summary>
public interface IExplosionPackWeaponData : IWeaponData
{
	/// <summary>In Havana.</summary>
	bool AllowThrowInsideExclusionRadius { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowThrowNearNeutralNPCs { get; set; }
	/// <summary>In Havana.</summary>
	bool CanAttachToBangers { get; set; }
	/// <summary>In Havana.</summary>
	bool CanAttachToTrees { get; set; }
	/// <summary>In Havana.</summary>
	bool CanAttachToVehicles { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> MeshPreview { get; set; }
	/// <summary>In Havana.</summary>
	float NeutralNPCTestRadius { get; set; }
	/// <summary>In Havana.</summary>
	float RayLength { get; set; }
	/// <summary>In Havana.</summary>
	bool UsePreview { get; set; }
}
