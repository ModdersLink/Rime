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
	/// TimedEventData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ITimedEventData :
		IDataContainer
	{
		/// <remarks>
		/// StartTime: 'UInt64' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		ulong StartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndTime: 'UInt64' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		ulong EndTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JoinableEndTime: 'UInt64' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		ulong JoinableEndTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventName: 'LocalizedString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedString? EventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventDescription: 'LocalizedString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedString? EventDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Status: 'TimedEventStatus' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ITimedEventStatus? Status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rewards: 'TimedEventReward[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ITimedEventReward?> Rewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Costs: 'TimedEventEntryCost[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ITimedEventEntryCost?> Costs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TournamentIdentity: 'TournamentIdent' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { TournamentName: "", TournamentGuid: "" } in Incom.<br/>
		/// </remarks>
		ITournamentIdent TournamentIdentity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimedEventID: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		int TimedEventID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scenario: 'MatchmakingScenario' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -1 in Incom.<br/>
		/// </remarks>
		MatchmakingScenario Scenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatCategory: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string StatCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentEvent: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string ParentEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventType: 'TimedEventType' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		TimedEventType EventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsStarted: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IsStarted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnded: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IsEnded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsJoinable: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IsJoinable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
