///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ScenarioWaypointData, declared in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IScenarioWaypointData :
		IAbstractLocoWaypointData
	{
		/// <remarks>
		/// PlayAnimation: 'PlayAnimationData' in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IPlayAnimationData? PlayAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioAntRef: 'AntRef' in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ScenarioAntRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioTask: 'ScenarioTaskData' in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { StartPoint: { x: -44444.0, y: -44444.0, z: -44444.0 }, EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, PlayAnimation: null, WorldAngle: -44.0, ScenarioId: -1, ActorId: -1, PartId: -1, LevelId: -1, ConnectTransforms: null, StartTurnDistance: 1.5, StartTimerDistance: 0.35, TriggerScenarioDelay: 0.0, TriggerScenario: true, UseClientPosition: false, ForceWaitForAnimationEnd: true, OvershootWaypoint: false } in Casablanca, Tunguska, { StartPoint: { x: -44444.0, y: -44444.0, z: -44444.0 }, EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, PlayAnimation: null, WorldAngle: -44.0, ScenarioId: -1, ActorId: -1, PartId: -1, LevelId: -1, ConnectTransforms: null, StartTurnDistance: 1.5, StartTimerDistance: 0.35, TriggerScenarioDelay: 0.0, TriggerScenario: true, UseClientPosition: false, ForceWaitForAnimation: false, OvershootWaypoint: false } in Havana, PVZGW1, Warsaw, Whiteshark, { StartPoint: { x: -44444.0, y: -44444.0, z: -44444.0 }, EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, PlayAnimation: null, ConnectTransforms: null, AnimationGuid: "00000000-0000-0000-0000-000000000000", WorldAngle: -44.0, ScenarioId: -1, ActorId: -1, PartId: -1, LevelId: -1, StartTurnDistance: 1.5, StartTimerDistance: 0.35, TriggerScenarioDelay: 0.0, StillTurnPrecision: 10.0, AnimationBlendInTime: 0.3, AnimationBlendOutTime: 0.3, TriggerScenario: true, UseClientPosition: false, ForceWaitForAnimation: false, OvershootWaypoint: false, AnimationIsLooping: false } in Incom, Walrus, { EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, StartPoint: { x: -44444.0, y: -44444.0, z: -44444.0 }, ScenarioId: -1, ActorId: -1, PartId: -1, LevelId: -1, WorldAngle: -44.0, ConnectTransforms: null, StartTurnDistance: 1.5, StartTimerDistance: 0.35, TriggerScenarioDelay: 0.0, TriggerScenario: true, UseClientPosition: false } in NFS12, Venice.<br/>
		/// </remarks>
		IScenarioTaskData ScenarioTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
