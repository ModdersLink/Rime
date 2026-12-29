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
	/// UnlockListInfo, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IUnlockListInfo :
		IDataContainer
	{
		/// <summary>
		/// The type of UnlockListInfo.UnlockInfos, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUnlockInfo?&gt;: 'UnlockInfo[]' from PVZGW2.<br/>
		/// IList&lt;IUnlockUIInfo?&gt;: 'UnlockUIInfo[]' from PVZGW3.<br/>
		/// </remarks>
		public union UnlockInfosUnion(IList<IUnlockInfo?>, IList<IUnlockUIInfo?>);

		/// <remarks>
		/// UnlockInfos: 'UnlockInfo[]' in PVZGW2, 'UnlockUIInfo[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		UnlockInfosUnion UnlockInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
