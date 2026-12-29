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
	/// PamStringListRow, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamStringListRow :
		IPamListRow
	{
		/// <remarks>
		/// LocalizedString: 'LocalizedString' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		ILocalizedString? LocalizedString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// String: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string String
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
