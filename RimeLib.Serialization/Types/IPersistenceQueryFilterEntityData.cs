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
	/// PersistenceQueryFilterEntityData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IPersistenceQueryFilterEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'QueryEntityResult' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { PointerCastToInt: 0 } in Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxResults: 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		uint MaxResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
