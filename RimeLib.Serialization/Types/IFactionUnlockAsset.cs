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
	/// FactionUnlockAsset, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IFactionUnlockAsset :
		IGatedUnlock
	{
		/// <remarks>
		/// FactionUnlockList: 'FactionUnlockInfo[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IFactionUnlockInfo> FactionUnlockList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
