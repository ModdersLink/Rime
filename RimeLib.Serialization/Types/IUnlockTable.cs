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
	/// UnlockTable, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUnlockTable :
		IAsset
	{
		/// <remarks>
		/// tableName: 'CString' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string tableName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Groups: 'UnlockGroup[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUnlockGroup?> Groups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
