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
	/// ResolveQueryToSoldierEntityData, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IResolveQueryToSoldierEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 2 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'QueryEntityResult' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston, Tunguska.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, { QueryEntityResultUniquID: 0, unused: 0 } in Glacier, Kingston, { PointerCastToInt: 0 } in Tunguska.<br/>
		/// </remarks>
		IQueryEntityResult Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
