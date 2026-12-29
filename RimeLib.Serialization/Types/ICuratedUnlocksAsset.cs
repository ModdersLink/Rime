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
	/// CuratedUnlocksAsset, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface ICuratedUnlocksAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CuratedLists: 'CuratedUnlockList[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ICuratedUnlockList> CuratedLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
