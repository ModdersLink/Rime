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

/// <summary>CommanderActionBaseData, in Havana, Warsaw.</summary>
public interface ICommanderActionBaseData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	CommanderActionType ActionType { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowRemovalOfFirstInstance { get; set; }
	/// <summary>In Havana.</summary>
	float CoolDownDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	float CoolDownDurationAfterAbortingWarmUp { get; set; }
	/// <summary>In Warsaw.</summary>
	float CoolDownDurationAfterEnabling { get; set; }
	/// <summary>In Warsaw.</summary>
	float CoolDownDurationAfterExecution { get; set; }
	/// <summary>In Warsaw.</summary>
	float ExecutionDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float InstanceExecutionDuration { get; set; }
	/// <summary>In Havana.</summary>
	int MaxInstanceAmount { get; set; }
	/// <summary>In Warsaw.</summary>
	float WarmUpDuration { get; set; }
}
