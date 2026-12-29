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
	/// SchedulableEntityData, declared in Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3.<br/>
	/// </remarks>
	public interface ISchedulableEntityData :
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
		/// TopLevelData: 'SchedulableHeader' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		ISchedulableHeader? TopLevelData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SchedulableData: 'AbstractConnectorSchedulableObject' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		IAbstractConnectorSchedulableObject? SchedulableData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
