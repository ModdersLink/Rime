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
	/// MatchStatCategory, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface IMatchStatCategory
	{
		/// <remarks>
		/// CategoryName: 'CString' in Contact, DAI.<br/>
		/// Flags: LayoutImmutable in Contact, DAI.<br/>
		/// Default: "" in Contact, DAI.<br/>
		/// </remarks>
		string CategoryName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchStatItems: 'MatchStatItem[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IMatchStatItem> MatchStatItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
