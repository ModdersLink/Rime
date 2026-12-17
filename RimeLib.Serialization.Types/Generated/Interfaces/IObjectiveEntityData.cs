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

/// <summary>ObjectiveEntityData, in Venice, Warsaw.</summary>
public interface IObjectiveEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DelayTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DisplaySuccess { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IMissionObjectiveHudData> HudData { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ObjectiveBriefSid { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ObjectiveSid { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ObjectiveType ObjectiveType { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	MessageReciever Reciever { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RetriggerSuccessOnShowObjective { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	SquadId SquadId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string SuccessSid { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	TeamId TeamId { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Tutorial { get; set; }
}
