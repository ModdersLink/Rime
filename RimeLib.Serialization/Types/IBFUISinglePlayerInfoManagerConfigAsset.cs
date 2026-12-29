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
	/// BFUISinglePlayerInfoManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUISinglePlayerInfoManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// LevelDataConfigs: '_type_0xc61b3e2d[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0xc61b3e2d> LevelDataConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Collectibles: 'BFUICollectibleItem[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUICollectibleItem> Collectibles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
