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
	/// RankReward, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IRankReward :
		IAbstractRankReward
	{
		/// <remarks>
		/// GateList: 'RankGateListAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IRankGateListAsset? GateList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankIndex: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		int RankIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankParameter: 'RankTypeParametersData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IRankTypeParametersData? RankParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CatalogItem: 'CatalogItemData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICatalogItemData? CatalogItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
