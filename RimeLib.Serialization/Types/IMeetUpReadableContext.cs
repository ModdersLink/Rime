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
	/// MeetUpReadableContext, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IMeetUpReadableContext :
		IBindrReadonlyContextData
	{
		/// <remarks>
		/// EntrantArray: 'MeetUpEntrantArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Entrants: null } in Excalibur.<br/>
		/// </remarks>
		IMeetUpEntrantArray EntrantArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntrantIds: 'UInt32[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<uint> EntrantIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapPOIEvents: 'MeetUpEventArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Events: null } in Excalibur.<br/>
		/// </remarks>
		IMeetUpEventArray MapPOIEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecommendedEvents: 'MeetUpEventArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Events: null } in Excalibur.<br/>
		/// </remarks>
		IMeetUpEventArray RecommendedEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableEvents: 'MeetUpEventArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Events: null } in Excalibur.<br/>
		/// </remarks>
		IMeetUpEventArray AvailableEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleTransforms: 'LinearTransform[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ILinearTransform> VehicleTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalEventsPerTier: 'Int32[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<int> TotalEventsPerTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeagueEventRival: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint LeagueEventRival
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfEntrants: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int NumberOfEntrants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeetUpCapacity: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int MeetUpCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalMultiTierEvents: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int TotalMultiTierEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetId: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint AssetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeagueEventType: 'LeagueType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: -1 in Excalibur.<br/>
		/// </remarks>
		LeagueType LeagueEventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalEntrantPositionIndex: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int LocalEntrantPositionIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAllEntrantsInMeetup: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsAllEntrantsInMeetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsContainHotPursuitEvent: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsContainHotPursuitEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFeaturedEvent: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool HasFeaturedEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFullyLocked: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsFullyLocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTemporarilyLocked: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsTemporarilyLocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasLeagueEvent: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool HasLeagueEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
