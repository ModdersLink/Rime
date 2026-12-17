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

/// <summary>CloseCombatSettings, in Havana, Warsaw.</summary>
public interface ICloseCombatSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float Distance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeightDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LostVisibilityTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPoseSettings> PoseSettings { get; set; }
}
