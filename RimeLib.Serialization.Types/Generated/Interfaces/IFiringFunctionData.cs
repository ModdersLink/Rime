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

/// <summary>FiringFunctionData, in Havana, Venice, Warsaw.</summary>
public interface IFiringFunctionData : IGameDataContainer
{
	IAmmoConfigData Ammo { get; set; }
	/// <summary>In Venice.</summary>
	float AmmoCrateReloadDelay { get; set; }
	List<IFiringDispersionData> Dispersion { get; set; }
	List<IFireEffectData> FireEffects1p { get; set; }
	List<IFireEffectData> FireEffects3p { get; set; }
	IFireLogicData FireLogic { get; set; }
	IOverHeatData OverHeat { get; set; }
	float SelfHealTimeWhenDeployed { get; set; }
	IShotConfigData Shot { get; set; }
	CtrRef<ISoundAsset> Sound { get; set; }
	bool UnlimitedAmmoForAI { get; set; }
	bool UsePrimaryAmmo { get; set; }
}
