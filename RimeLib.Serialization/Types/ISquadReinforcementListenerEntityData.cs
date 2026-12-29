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
	/// SquadReinforcementListenerEntityData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISquadReinforcementListenerEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of SquadReinforcementListenerEntityData.UnlockAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUnlockAssetBase?&gt;: 'UnlockAssetBase[]' from Casablanca.<br/>
		/// IList&lt;IUnlockAsset?&gt;: 'UnlockAsset[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union UnlockAssetsUnion(IList<IUnlockAssetBase?>, IList<IUnlockAsset?>);

		/// <remarks>
		/// UnlockAssets: 'UnlockAssetBase[]' in Casablanca, 'UnlockAsset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		UnlockAssetsUnion UnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
