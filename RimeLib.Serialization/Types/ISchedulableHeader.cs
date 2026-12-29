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
	/// SchedulableHeader, declared in Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3.<br/>
	/// </remarks>
	public interface ISchedulableHeader :
		ITopLevelSchedulableObjects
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
		/// Properties: 'AbstractChildSchedulableData[]' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		IList<IAbstractChildSchedulableData?> Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CachingRule: 'BlueMoonCachingRule' in Incom, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: 0 in Incom, PVZGW3.<br/>
		/// </remarks>
		BlueMoonCachingRule CachingRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SchedulableName: 'CString' in Incom, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: "" in Incom, PVZGW3.<br/>
		/// </remarks>
		string SchedulableName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SchedulableId: 'CString' in Incom, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: "" in Incom, PVZGW3.<br/>
		/// </remarks>
		string SchedulableId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
