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
	/// BFUIPlayerProfileStatRow, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlayerProfileStatRow
	{
		/// <remarks>
		/// StatCategoryCode: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string StatCategoryCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'BFUIPlayerProfileStat[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIPlayerProfileStat?> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatCodes: 'CString[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<string> StatCodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemGuid: 'Guid' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Glacier.<br/>
		/// </remarks>
		Guid ItemGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
