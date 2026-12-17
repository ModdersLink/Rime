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

/// <summary>SectorJamActionData, in Warsaw.</summary>
public interface ISectorJamActionData : ICommanderActionBaseData
{
	/// <summary>In Warsaw.</summary>
	float DamagePulseFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPrefabBlueprint> EMPDronePrefabBlueprint { get; set; }
	/// <summary>In Warsaw.</summary>
	float EMPGunshipDamagePerSecond { get; set; }
	/// <summary>In Warsaw.</summary>
	float EMPTomahawkDamagePerSecond { get; set; }
	/// <summary>In Warsaw.</summary>
	float JamRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	float PrefabSpawnHeightOffset { get; set; }
}
