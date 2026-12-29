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
	/// UIUpdateFriendsSuggestionSettingDataBinding, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IUIUpdateFriendsSuggestionSettingDataBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// AllowFriendSuggestions: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo AllowFriendSuggestions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ErrorDescription: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo ErrorDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
