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
	/// NotificationEntityData, declared in DAI, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, PVZGW3.<br/>
	/// </remarks>
	public interface INotificationEntityData :
		INotificationEntityBaseData,
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in DAI, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, PVZGW3.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShelfDataID: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string ShelfDataID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegisterWithNotificationManager: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// </remarks>
		bool RegisterWithNotificationManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
