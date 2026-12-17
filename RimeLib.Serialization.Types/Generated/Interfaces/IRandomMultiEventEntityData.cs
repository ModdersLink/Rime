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

/// <summary>RandomMultiEventEntityData, in Havana, Venice, Warsaw.</summary>
public interface IRandomMultiEventEntityData : IEntityData
{
	bool DisableOutputOnTrigger { get; set; }
	List<float> RandomEventWeight { get; set; }
	Realm Realm { get; set; }
	bool ResetOutputsWhenAllHasTriggered { get; set; }
	/// <summary>In Havana.</summary>
	bool TrueRandom { get; set; }
	bool UniformDistribution { get; set; }
}
