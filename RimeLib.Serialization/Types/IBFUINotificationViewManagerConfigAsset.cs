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
	/// BFUINotificationViewManagerConfigAsset, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IBFUINotificationViewManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// NotificationsDataBinding: 'DiceDataBindingDefinitionAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? NotificationsDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueSize: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5 in Kingston.<br/>
		/// </remarks>
		int QueueSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
