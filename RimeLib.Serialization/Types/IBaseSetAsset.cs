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
	/// BaseSetAsset, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBaseSetAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Unlocks: 'UnlockAssetBase[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> Unlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
