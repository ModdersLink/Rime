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

/// <summary>AttackSettings, in Havana, Warsaw.</summary>
public interface IAttackSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	AICombatIntensity CombatIntensity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAttackCoverRequestSettings CoverRequestSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverControlSettings> CoverSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> GoalCoverQuery { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> HideCoverQuery { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAttackCoverRequestSettings IndoorCoverRequestSettings { get; set; }
	/// <summary>In Havana.</summary>
	float MaxCoverDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MaxCoverDistanceNotReachable { get; set; }
	/// <summary>In Havana.</summary>
	float MinCoverDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMoveSettings> MoveSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAttackCoverRequestSettings OutdoorCoverRequestSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IProjectileSettings> ProjectileSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> ProtectionCoverQuery { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> ValidCoverQuery { get; set; }
}
