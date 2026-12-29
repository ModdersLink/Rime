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
	/// ChallengeDetailSimpleListRow, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// Default of ChallengeDetailRow.RowType: 1 in Dingo.<br/>
	/// </remarks>
	public interface IChallengeDetailSimpleListRow :
		IChallengeDetailRow
	{
		/// <remarks>
		/// Header: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string Header
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Labels: 'CString[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<string> Labels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
