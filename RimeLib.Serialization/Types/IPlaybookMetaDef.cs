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
	/// PlaybookMetaDef, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IPlaybookMetaDef :
		IMarketplaceItemData
	{
		/// <remarks>
		/// PlaybookID: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		string PlaybookID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playsheets: 'TieredPlaysheet[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ITieredPlaysheet> Playsheets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
