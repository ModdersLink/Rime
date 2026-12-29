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
	/// UIMenuData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIMenuData :
		IDataContainer
	{
		/// <remarks>
		/// MenuUniqueID: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string MenuUniqueID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuItems: 'UIMenuItem[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IUIMenuItem?> MenuItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
