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

/// <summary>SupplyDropActionData, in Warsaw.</summary>
public interface ISupplyDropActionData : ICommanderActionBaseData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IPrefabBlueprint> CratePrefabBlueprint { get; set; }
	/// <summary>In Warsaw.</summary>
	float CrateTimeToLive { get; set; }
}
