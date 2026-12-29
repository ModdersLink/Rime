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
	/// SchedulableIOEntityData, declared in Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3.<br/>
	/// </remarks>
	public interface ISchedulableIOEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Incom, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: 2 in Incom, PVZGW3.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IOConnectionDataType: 'AbstractConnectorSchedulableObject' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		IAbstractConnectorSchedulableObject? IOConnectionDataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AbstractConnectorSchedulableObject' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		IAbstractConnectorSchedulableObject? In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
