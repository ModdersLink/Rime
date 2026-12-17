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

/// <summary>LogicBombActionData, in Havana.</summary>
public interface ILogicBombActionData : ICommanderActionBaseData
{
	/// <summary>In Havana.</summary>
	float NullifyDelay { get; set; }
	/// <summary>In Havana.</summary>
	float PackingSpeedModifier { get; set; }
	/// <summary>In Havana.</summary>
	int SimPlayerAmount { get; set; }
}
