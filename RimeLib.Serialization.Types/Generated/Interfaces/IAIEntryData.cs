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

/// <summary>AIEntryData, in Havana, Venice, Warsaw.</summary>
public interface IAIEntryData : IGameAIEntryData
{
	/// <summary>In Venice.</summary>
	CtrRef<IArmamentData> Armament { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAIVehicleBehaviourData> EquipmentType { get; set; }
	/// <summary>In Venice.</summary>
	bool Forbidden { get; set; }
	/// <summary>In Venice.</summary>
	bool HasExposedSoldier { get; set; }
	/// <summary>In Venice.</summary>
	bool InterludeOnly { get; set; }
	/// <summary>In Venice.</summary>
	bool InvalidForAI { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMobilityData> Mobility { get; set; }
	/// <summary>In Venice.</summary>
	float ReuseTime { get; set; }
	/// <summary>In Venice.</summary>
	StrengthType StrengthType { get; set; }
}
