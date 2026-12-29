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
	/// FloatProvider_BWStatsGetAggregatedValue, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IFloatProvider_BWStatsGetAggregatedValue :
		IFloatProvider
	{
		/// <remarks>
		/// StatLookup: 'BWAggregatedStatLookup' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { StatReference: null, AggregatedStatKey: "" } in Contact.<br/>
		/// </remarks>
		IBWAggregatedStatLookup StatLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Source: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggregationMethod: 'BWAggregatedStatOperations' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		BWAggregatedStatOperations AggregationMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggregationMethodOverride: 'BWStatAggregationAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWStatAggregationAsset? AggregationMethodOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
