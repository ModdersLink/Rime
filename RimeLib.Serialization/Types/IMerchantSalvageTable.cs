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
	/// MerchantSalvageTable, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IMerchantSalvageTable :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Rows: 'MerchantSalvageRow[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IMerchantSalvageRow> Rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
