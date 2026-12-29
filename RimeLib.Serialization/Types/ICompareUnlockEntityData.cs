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
	/// CompareUnlockEntityData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface ICompareUnlockEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 2 in Havana.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockGuids: 'Guid[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<Guid> UnlockGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
