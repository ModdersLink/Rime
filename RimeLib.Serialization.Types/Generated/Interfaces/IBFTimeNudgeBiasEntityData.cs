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

/// <summary>BFTimeNudgeBiasEntityData, in Havana, Warsaw.</summary>
public interface IBFTimeNudgeBiasEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AllowFastReplication { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeNudgeBias { get; set; }
}
