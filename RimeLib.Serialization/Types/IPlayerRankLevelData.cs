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
	/// PlayerRankLevelData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPlayerRankLevelData :
		IDataContainer
	{
		/// <remarks>
		/// RankNeeded: 'UInt32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint RankNeeded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageName: 'CString' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string ImageName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
