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

/// <summary>BFAIEncounterManagerEntityData, in Havana.</summary>
public interface IBFAIEncounterManagerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool ConditionA { get; set; }
	/// <summary>In Havana.</summary>
	bool ConditionB { get; set; }
	/// <summary>In Havana.</summary>
	List<IEncounterConfig> Encounters { get; set; }
	/// <summary>In Havana.</summary>
	uint EventCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	bool SaveState { get; set; }
}
