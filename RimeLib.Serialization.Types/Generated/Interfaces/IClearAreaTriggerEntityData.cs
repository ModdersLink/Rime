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

/// <summary>ClearAreaTriggerEntityData, in Venice, Warsaw.</summary>
public interface IClearAreaTriggerEntityData : ITriggerEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool ExcludeImmortalSoldiersInTeam { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveBangers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveDebrisClusters { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveEffects { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveMeshProxies { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveSoldiers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveStaticModels { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RemoveVehicles { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	TeamId TeamOfImmortalSoldiers { get; set; }
}
