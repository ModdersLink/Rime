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
	/// TargetCyclingEntityData, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ITargetCyclingEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialTarget: 'QueryEntityResult' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston, Tunguska, Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus, { QueryEntityResultUniquID: 0, unused: 0 } in Glacier, Kingston, { PointerCastToInt: 0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult InitialTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetList: 'QueryEntityResult' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston, Tunguska, Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus, { QueryEntityResultUniquID: 0, unused: 0 } in Glacier, Kingston, { PointerCastToInt: 0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult TargetList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
