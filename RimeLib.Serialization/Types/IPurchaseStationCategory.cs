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
	/// PurchaseStationCategory, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IPurchaseStationCategory
	{
		/// <remarks>
		/// CategoryNameSid: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		string CategoryNameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemList: 'PurchaseStationItem[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IPurchaseStationItem> ItemList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
