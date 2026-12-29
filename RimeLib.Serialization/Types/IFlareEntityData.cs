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
	/// FlareEntityData, declared in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IFlareEntityData :
		IGrenadeEntityData
	{
		/// <remarks>
		/// FlareRange: 'Float32' in Casablanca, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 5.0 in Casablanca, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FlareRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlareEntityDataAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt FlareEntityDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
