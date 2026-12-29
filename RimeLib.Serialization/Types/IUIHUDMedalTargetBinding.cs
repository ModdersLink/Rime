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
	/// UIHUDMedalTargetBinding, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IUIHUDMedalTargetBinding :
		IHUDDataBinding
	{
		/// <remarks>
		/// MedalValue: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo MedalValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeValue: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo TimeValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
