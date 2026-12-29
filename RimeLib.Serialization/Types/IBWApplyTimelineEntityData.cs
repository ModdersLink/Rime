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
	/// BWApplyTimelineEntityData, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWApplyTimelineEntityData :
		IEntityData,
		IBWApplyTimelineEntityBaseData,
		IActionIteratorEntityBaseData
	{
		/// <summary>
		/// The type of BWApplyTimelineEntityData.TimelinesToApply, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBWExecutingTimelineData?&gt;: 'BWExecutingTimelineData[]' from Beyond.<br/>
		/// IList&lt;IGhostedExecutingTimelineData?&gt;: 'GhostedExecutingTimelineData[]' from DAI.<br/>
		/// </remarks>
		public union TimelinesToApplyUnion(IList<IBWExecutingTimelineData?>, IList<IGhostedExecutingTimelineData?>);

		/// <summary>
		/// The type of BWApplyTimelineEntityData.Timelines, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGhostedExecutingTimelineData?&gt;: 'GhostedExecutingTimelineData[]' from Contact.<br/>
		/// IList&lt;IBWTimelineReference&gt;: 'BWTimelineReference[]' from DAI.<br/>
		/// IList&lt;IBWExecutingTimelineData?&gt;: 'BWExecutingTimelineData[]' from Morrison.<br/>
		/// </remarks>
		public union TimelinesUnion(IList<IGhostedExecutingTimelineData?>, IList<IBWTimelineReference>, IList<IBWExecutingTimelineData?>);

		/// <remarks>
		/// AdditionalTags: 'BWTimelineTagRef[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<IBWTimelineTagRef> AdditionalTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelinesToApply: 'BWExecutingTimelineData[]' in Beyond, 'GhostedExecutingTimelineData[]' in DAI.<br/>
		/// Flags: none in Beyond, DAI.<br/>
		/// </remarks>
		TimelinesToApplyUnion TimelinesToApply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSeed: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		uint DataSeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, DAI, Morrison.<br/>
		/// Default: 2 in Beyond, DAI, Morrison.<br/>
		/// </remarks>
		new Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSubLevelEntityBus: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool UseSubLevelEntityBus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeEntityOnEvent: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: true in Beyond, Morrison.<br/>
		/// </remarks>
		bool IncludeEntityOnEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Timelines: 'GhostedExecutingTimelineData[]' in Contact, 'BWTimelineReference[]' in DAI, 'BWExecutingTimelineData[]' in Morrison.<br/>
		/// Flags: none in Contact, DAI, Morrison.<br/>
		/// </remarks>
		TimelinesUnion Timelines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyMemberID: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int PartyMemberID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransform: 'LinearTransform' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in DAI.<br/>
		/// </remarks>
		ILinearTransform TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CasterInputList: 'SpatialEntityList' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISpatialEntityList? CasterInputList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartnerInputList: 'SpatialEntityList' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISpatialEntityList? PartnerInputList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyTimelinesToTriggeringCharacter: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool ApplyTimelinesToTriggeringCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveTimelineDuplicates: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool RemoveTimelineDuplicates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasNonGhostedTimelinesFromTemplate: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HasNonGhostedTimelinesFromTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasNonGhostedTimelines: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HasNonGhostedTimelines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveAppliedTimelinesOnDestruction: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool RemoveAppliedTimelinesOnDestruction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
