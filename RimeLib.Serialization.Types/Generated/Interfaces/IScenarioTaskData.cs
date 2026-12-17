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

/// <summary>ScenarioTaskData, in Havana, Venice, Warsaw.</summary>
public interface IScenarioTaskData : IEbxSerializable
{
	int ActorId { get; set; }
	List<LinearTransform> ConnectTransforms { get; set; }
	Vec3 EndPointWorldOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceWaitForAnimation { get; set; }
	int LevelId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OvershootWaypoint { get; set; }
	int PartId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPlayAnimationData> PlayAnimation { get; set; }
	int ScenarioId { get; set; }
	Vec3 StartPoint { get; set; }
	float StartTimerDistance { get; set; }
	float StartTurnDistance { get; set; }
	bool TriggerScenario { get; set; }
	float TriggerScenarioDelay { get; set; }
	bool UseClientPosition { get; set; }
	float WorldAngle { get; set; }
}
