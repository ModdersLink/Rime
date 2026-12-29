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
	/// BattlepackAsset, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBattlepackAsset :
		IAsset
	{
		/// <summary>
		/// The type of BattlepackAsset.BattlepackInfos, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBasicUnlockInfo&gt;: 'BasicUnlockInfo[]' from Havana, Tunguska, Warsaw.<br/>
		/// IList&lt;IBattlepackInfo&gt;: 'BattlepackInfo[]' from PVZGW1.<br/>
		/// </remarks>
		public union BattlepackInfosUnion(IList<IBasicUnlockInfo>, IList<IBattlepackInfo>);

		/// <remarks>
		/// BattlepackItemUnlockIdentifiers: 'UInt32[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<uint> BattlepackItemUnlockIdentifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlepackInfos: 'BasicUnlockInfo[]' in Havana, Tunguska, Warsaw, 'BattlepackInfo[]' in PVZGW1.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		BattlepackInfosUnion BattlepackInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoolInfos: 'BasicPoolInfo[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IBasicPoolInfo> PoolInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostItems: 'BattlepackBoostItem[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<IBattlepackBoostItem?> BoostItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Boosts: 'BoostData[]' in PVZGW1, Warsaw.<br/>
		/// Flags: none in PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IBoostData?> Boosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockInfos: 'BasicUnlockInfo[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IBasicUnlockInfo> UnlockInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PremiumIds: 'UInt32[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<uint> PremiumIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VeteranIds: 'UInt32[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<uint> VeteranIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponIds: 'UInt32[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<uint> WeaponIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
