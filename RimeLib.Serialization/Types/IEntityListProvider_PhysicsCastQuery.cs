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
	/// EntityListProvider_PhysicsCastQuery, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IEntityListProvider_PhysicsCastQuery :
		IEntityListProvider
	{
		/// <remarks>
		/// Data: 'PhysicsCastQueryProviderData' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// Default: { EntityFilter: null, Start: null, ExcludedEntities: null, End: null, Radius: null, DataId: 0, RadiusWarningOverride: 0.0, Flags: { Value: 0 }, Preset: -1330004512, DistanceWarningOverride: 0.0, KeepAliveFrames: 0, MaxResults: 1, FailOnInvalidEntity: false, IsEndRelativeToStart: false, ExcludeSelf: true } in Beyond, { Start: null, EntityFilter: null, ExcludedEntities: null, DisambiguationId: null, End: null, StartForwardAdjustment: null, StartPerpindicularAdjustment: null, EndPerpindicularAdjustment: null, Radius: null, EndBackwardAdjustment: null, DistanceWarningOverride: 0.0, Flags: { Value: 0 }, Preset: -1330004512, RadiusWarningOverride: 0.0, WantsEndPointAdjustment: false, IsEndRelativeToStart: false, IsGlobalQuery: false, ExcludeSelf: true, WantsPerpindicularAdjustment: false, AdjustEndPointsForRadius: true, PauseDuringKeepAliveFrames: false, MaxResults: 1, FailOnInvalidEntity: false, KeepAliveFrames: 1 } in Glacier, { StartForwardAdjustment: null, Radius: null, EndBackwardAdjustment: null, End: null, DisambiguationId: null, StartPerpindicularAdjustment: null, ExcludedEntities: null, EndPerpindicularAdjustment: null, EntityFilter: null, Start: null, RadiusWarningOverride: 0.0, DistanceWarningOverride: 0.0, Preset: -1330004512, Flags: { Value: 0 }, AdjustEndPointsForRadius: true, ExcludeSelf: true, WantsPerpindicularAdjustment: false, IsEndRelativeToStart: false, IsGlobalQuery: false, WantsEndPointAdjustment: false, MaxResults: 1, FailOnInvalidEntity: false, PauseDuringKeepAliveFrames: false, KeepAliveFrames: 1 } in Morrison.<br/>
		/// </remarks>
		IPhysicsCastQueryProviderData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResultOption: 'EntityListProvider_PhysicsCastQuery_ResultOption' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		EntityListProvider_PhysicsCastQuery_ResultOption ResultOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
