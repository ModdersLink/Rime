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

/// <summary>BFAI2SystemData, in Havana, Warsaw.</summary>
public interface IBFAI2SystemData : IGameAISystem
{
	/// <summary>In Havana, Warsaw.</summary>
	IAreaBookingSettings AreaBookingSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFCoverConstantData> CoverConstants { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IDamageAndPrecisionData DamageAndPrecision { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionSettings EvasionSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFiringPatternCollectionData> FiringPatternCollection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPreferredRange> PreferredRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IShootingData Shooting { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISquadEngageData SquadEngageData { get; set; }
	/// <summary>In Havana.</summary>
	List<ITacticLimit> TacticLimitArray { get; set; }
	/// <summary>In Havana.</summary>
	List<ITacticalWeaponRangeData> TacticalWeaponRangeSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITargetingData Targeting { get; set; }
}
