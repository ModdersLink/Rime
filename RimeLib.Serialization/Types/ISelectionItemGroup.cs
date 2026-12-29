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
	/// SelectionItemGroup, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface ISelectionItemGroup
	{
		/// <remarks>
		/// GroupName: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string GroupName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variations: 'SelectionItemData[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<ISelectionItemData> Variations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
