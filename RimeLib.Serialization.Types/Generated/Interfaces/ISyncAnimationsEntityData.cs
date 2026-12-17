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

/// <summary>SyncAnimationsEntityData, in Venice.</summary>
public interface ISyncAnimationsEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Venice.</summary>
	float NearEndEventTime { get; set; }
	/// <summary>In Venice.</summary>
	bool StartServerPaused { get; set; }
}
