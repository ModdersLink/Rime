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

/// <summary>MobileSpawnComponentData, in Havana, Venice, Warsaw.</summary>
public interface IMobileSpawnComponentData : IComponentData
{
	/// <summary>In Havana.</summary>
	bool AlwaysAllowTeamSpawn { get; set; }
	/// <summary>In Havana.</summary>
	bool ApplyCooldownToUser { get; set; }
	/// <summary>In Havana.</summary>
	bool CheckAboveForSpawn { get; set; }
	/// <summary>In Havana.</summary>
	bool CooldownOnInit { get; set; }
	/// <summary>In Havana.</summary>
	float CooldownTime { get; set; }
	bool EnterMobileSpawnPoint { get; set; }
	/// <summary>In Havana.</summary>
	bool IsAffectedByRFJammer { get; set; }
	/// <summary>In Venice.</summary>
	string NameSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ParachuteInstantDeployAtSpawn { get; set; }
	float ParachuteSpawnDistance { get; set; }
	float ParachuteSpawnRadiusMax { get; set; }
	float ParachuteSpawnRadiusMin { get; set; }
}
