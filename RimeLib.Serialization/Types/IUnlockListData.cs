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
	/// UnlockListData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IUnlockListData :
		IGameDataContainer
	{
		/// <summary>
		/// The type of UnlockListData.Unlocks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUnlockAssetBase?&gt;: 'UnlockAssetBase[]' from PVZGW2.<br/>
		/// IList&lt;IAsset?&gt;: 'Asset[]' from PVZGW3.<br/>
		/// </remarks>
		public union UnlocksUnion(IList<IUnlockAssetBase?>, IList<IAsset?>);

		/// <remarks>
		/// Unlocks: 'UnlockAssetBase[]' in PVZGW2, 'Asset[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		UnlocksUnion Unlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildUnlocks: 'UnlockListData[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IUnlockListData?> ChildUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
