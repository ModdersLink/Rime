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
	/// RemoteStateEntityData, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IRemoteStateEntityData :
		ISimpleStateEntityBaseData
	{
		/// <remarks>
		/// EntitiesToSetStateOn: 'QueryEntityResult' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus, { PointerCastToInt: 0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult EntitiesToSetStateOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitiesToQueryStateFrom: 'QueryEntityResult' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus, { PointerCastToInt: 0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult EntitiesToQueryStateFrom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
