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
	/// StatUnlockPairList, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IStatUnlockPairList :
		IAsset
	{
		/// <remarks>
		/// StatUnlockPairs: 'StatUnlockPair[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IStatUnlockPair?> StatUnlockPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
