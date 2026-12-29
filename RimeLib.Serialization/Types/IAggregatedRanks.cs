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
	/// AggregatedRanks, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAggregatedRanks :
		IAsset
	{
		/// <remarks>
		/// RankSyncInfo: 'RankSyncInfo' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Precisions: null, Caps: null, RankCount: 0 } in Casablanca.<br/>
		/// </remarks>
		IRankSyncInfo RankSyncInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeRanks: 'AssetReference[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IAssetReference> RuntimeRanks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
