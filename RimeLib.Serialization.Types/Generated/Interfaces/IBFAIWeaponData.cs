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

/// <summary>BFAIWeaponData, in Havana, Warsaw.</summary>
public interface IBFAIWeaponData : IGameAIWeaponData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBurstIntervalPattern> BurstIntervalPattern { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IDamageModifier> DamageModifier { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ExplosiveProjectileSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFiringIntervalPattern> FiringIntervalPattern { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	FiringWeaponClass FiringWeaponClass { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IWeaponRestrictions> FriendlyWeaponRestrictions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IHearingModifier> HearingModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IWeaponHitProbability> HumanTargetHitProbability { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPreferredRange> IndoorPreferredRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaximumUsageDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumUsageDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPreferredRange> OutdoorPreferredRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPreferredRange> PreferredRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISpecialBehavior> SpecialBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISprayPattern> SprayPattern { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISuppressedBehavior> SuppressedBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITargetModifier> TargetModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ValidAgainst ValidAgainst { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVehicleAimerSettings> VehicleAimerSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVehicleInaccuracySettings> VehicleInaccuracySettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVisionModifier> VisionModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	VoPrimaryFireType VoPrimaryFireType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponRange { get; set; }
}
