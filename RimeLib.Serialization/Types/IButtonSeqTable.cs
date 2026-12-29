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
	/// ButtonSeqTable, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IButtonSeqTable :
		IAsset
	{
		/// <summary>
		/// The type of ButtonSeqTable.Table, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xd899f52a&gt;: '_type_0xd899f52a[]' from Dingo.<br/>
		/// IList&lt;I_type_0x6be17a94&gt;: '_type_0x6be17a94[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union TableUnion(IList<I_type_0xd899f52a>, IList<I_type_0x6be17a94>);

		/// <remarks>
		/// Table: '_type_0xd899f52a[]' in Dingo, '_type_0x6be17a94[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		TableUnion Table
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
