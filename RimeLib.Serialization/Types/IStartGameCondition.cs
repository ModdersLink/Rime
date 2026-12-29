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
	/// StartGameCondition, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25.<br/>
	/// </remarks>
	public interface IStartGameCondition
	{
		/// <remarks>
		/// StartBallPosition: 'OptionalVec3' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Value: { x: 0.0, y: 0.0, z: 0.0 }, Engaged: false } in FC25.<br/>
		/// </remarks>
		IOptionalVec3 StartBallPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Injuries: 'InjuryInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IInjuryInfo> Injuries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamInfo: 'TeamStatInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<ITeamStatInfo> TeamInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subs: 'SubInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<ISubInfo> Subs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WallPlayers: 'DatabaseId[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IDatabaseId> WallPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shots: 'FailedShotInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IFailedShotInfo> Shots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Goals: 'GoalInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IGoalInfo> Goals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerInfo: 'PlayerStatInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IPlayerStatInfo> PlayerInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartClockTime: 'OptionalHalfTypeAndSecsData' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Value: { HalfType: 0, Seconds: 0 }, Engaged: false } in FC25.<br/>
		/// </remarks>
		IOptionalHalfTypeAndSecsData StartClockTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIdWithPossession: 'OptionalPlayerId' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Value: { Index: -1, Team: -1 }, Engaged: false } in FC25.<br/>
		/// </remarks>
		IOptionalPlayerId PlayerIdWithPossession
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetplayType: 'OptionalSetplayType' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Value: 0, Engaged: false } in FC25.<br/>
		/// </remarks>
		IOptionalSetplayType SetplayType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerDbIdWithPossession: 'OptionalDatabaseId' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Value: { Id: 0 }, Engaged: false } in FC25.<br/>
		/// </remarks>
		IOptionalDatabaseId PlayerDbIdWithPossession
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartTeamPossession: 'TeamSide' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		TeamSide StartTeamPossession
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartTeamFirstKickoff: 'TeamSide' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		TeamSide StartTeamFirstKickoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndHalfType: 'HalfType' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 5 in FC25.<br/>
		/// </remarks>
		HalfType EndHalfType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinutesOfInjuryTime: 'OptionalU16' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Value: 0, Engaged: false } in FC25.<br/>
		/// </remarks>
		IOptionalU16 MinutesOfInjuryTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPitchDirectionSwapped: 'Boolean' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool IsPitchDirectionSwapped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableUCC: 'Boolean' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: true in FC25.<br/>
		/// </remarks>
		bool EnableUCC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
