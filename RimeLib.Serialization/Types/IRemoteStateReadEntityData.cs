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
	/// RemoteStateReadEntityData, declared in Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IRemoteStateReadEntityData :
		IRemoteStateEntityData,
		ISimpleStateEntityBaseData
	{
		/// <remarks>
		/// EntitiesToQueryStateFrom: 'QueryEntityResult' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Kingston, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { QueryEntityResultUniquID: 0, unused: 0 } in Glacier, Kingston, { QueryEntityResultUniquID: 0, Unused: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		new IQueryEntityResult EntitiesToQueryStateFrom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		new Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
