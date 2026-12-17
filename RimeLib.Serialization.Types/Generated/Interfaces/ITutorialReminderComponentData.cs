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

/// <summary>TutorialReminderComponentData, in Havana.</summary>
public interface ITutorialReminderComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FireRateTooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Gadget1TooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Gadget2TooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PrimaryWeaponTooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReloadTooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	float ReloadTooltipTreshold { get; set; }
	/// <summary>In Havana.</summary>
	float ReminderDelay { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SawFreezeTooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ScannerTooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	float SprintingDistance { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SprintingTooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	float StealthDistance { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StealthTooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponCrateDistance { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> WeaponCrateTooltipAsset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ZoomInTooltipAsset { get; set; }
}
