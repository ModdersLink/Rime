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
	/// ScenarioPathlinkData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IScenarioPathlinkData :
		IAIPathLinkData
	{
		/// <remarks>
		/// ScenarioAnimationData: 'ScenarioAnimationData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { PlayAnimation: null } in Casablanca.<br/>
		/// </remarks>
		IScenarioAnimationData ScenarioAnimationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioWaypointData: 'ScenarioTaskData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { StartPoint: { x: -44444.0, y: -44444.0, z: -44444.0 }, EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, PlayAnimation: null, WorldAngle: -44.0, ScenarioId: -1, ActorId: -1, PartId: -1, LevelId: -1, ConnectTransforms: null, StartTurnDistance: 1.5, StartTimerDistance: 0.35, TriggerScenarioDelay: 0.0, TriggerScenario: true, UseClientPosition: false, ForceWaitForAnimationEnd: true, OvershootWaypoint: false } in Casablanca.<br/>
		/// </remarks>
		IScenarioTaskData ScenarioWaypointData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioTask: 'ScenarioTaskData' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { StartPoint: { x: -44444.0, y: -44444.0, z: -44444.0 }, EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, PlayAnimation: null, ConnectTransforms: null, AnimationGuid: "00000000-0000-0000-0000-000000000000", WorldAngle: -44.0, ScenarioId: -1, ActorId: -1, PartId: -1, LevelId: -1, StartTurnDistance: 1.5, StartTimerDistance: 0.35, TriggerScenarioDelay: 0.0, StillTurnPrecision: 10.0, AnimationBlendInTime: 0.3, AnimationBlendOutTime: 0.3, TriggerScenario: true, UseClientPosition: false, ForceWaitForAnimation: false, OvershootWaypoint: false, AnimationIsLooping: false } in Incom, Walrus, { StartPoint: { x: -44444.0, y: -44444.0, z: -44444.0 }, EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, PlayAnimation: null, WorldAngle: -44.0, ScenarioId: -1, ActorId: -1, PartId: -1, LevelId: -1, ConnectTransforms: null, StartTurnDistance: 1.5, StartTimerDistance: 0.35, TriggerScenarioDelay: 0.0, TriggerScenario: true, UseClientPosition: false, ForceWaitForAnimationEnd: true, OvershootWaypoint: false } in Tunguska, { StartPoint: { x: -44444.0, y: -44444.0, z: -44444.0 }, EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, PlayAnimation: null, WorldAngle: -44.0, ScenarioId: -1, ActorId: -1, PartId: -1, LevelId: -1, ConnectTransforms: null, StartTurnDistance: 1.5, StartTimerDistance: 0.35, TriggerScenarioDelay: 0.0, TriggerScenario: true, UseClientPosition: false, ForceWaitForAnimation: false, OvershootWaypoint: false } in Whiteshark.<br/>
		/// </remarks>
		IScenarioTaskData ScenarioTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayAnimation: 'PlayAnimationData' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IPlayAnimationData? PlayAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
