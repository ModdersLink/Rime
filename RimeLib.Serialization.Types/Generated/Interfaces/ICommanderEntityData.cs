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

/// <summary>CommanderEntityData, in Havana, Warsaw.</summary>
public interface ICommanderEntityData : IGameComponentEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AdjustCameraToTerrain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int CommanderActionDisplayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CommanderViewWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> GlobalActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GlobalEMPDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InitialMutinyDisabledDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICharacterCustomizationAsset> Kit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LocalEMPPulseDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MutinyDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MutinyThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RatingCooldown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> SquadBarActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SquadBarPointsPerSegment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadRequestDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	TeamId Team { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TopDownCameraSpeed { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Tunables { get; set; }
}
