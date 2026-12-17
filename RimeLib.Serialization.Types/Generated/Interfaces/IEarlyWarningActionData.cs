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

/// <summary>EarlyWarningActionData, in Warsaw.</summary>
public interface IEarlyWarningActionData : ICommanderActionBaseData
{
	/// <summary>In Warsaw.</summary>
	float TimeToLive { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPrefabBlueprint> WarningPrefabBlueprint { get; set; }
}
