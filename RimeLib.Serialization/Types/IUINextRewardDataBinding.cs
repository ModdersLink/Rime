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
	/// UINextRewardDataBinding, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IUINextRewardDataBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// NextRewardType: 'UINextRewardType' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		UINextRewardType NextRewardType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardInfo: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo RewardInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnToggleChange: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo OnToggleChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToggleTitle: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string ToggleTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
