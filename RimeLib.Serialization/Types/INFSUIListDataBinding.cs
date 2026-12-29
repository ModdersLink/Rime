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
	/// NFSUIListDataBinding, declared in Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Venice.<br/>
	/// </remarks>
	public interface INFSUIListDataBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// Refresh: 'UIDataSourceInfo' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		IUIDataSourceInfo Refresh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'UIListItem[]' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IList<IUIListItem> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
