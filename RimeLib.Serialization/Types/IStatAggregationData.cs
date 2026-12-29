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
	/// StatAggregationData, declared in Casablanca, Kingston, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Talladega.<br/>
	/// </remarks>
	public interface IStatAggregationData :
		IAsset,
		ISuperSimBaseData
	{
		/// <remarks>
		/// RuntimeRootNodes: 'AssetReference[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IAssetReference> RuntimeRootNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatAggregationFlowS: 'StatAggregationFlowData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IStatAggregationFlowData?> StatAggregationFlowS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeasonList: 'CareerSeasonList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		ICareerSeasonList? SeasonList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stage: 'CareerStage' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { RoundIndex: 0, SeasonIndex: 0, SubSeasonIndex: 0, EventSetPairIndex: 0, IsInPlayoffs: false } in Talladega.<br/>
		/// </remarks>
		ICareerStage Stage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
