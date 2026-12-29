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
	/// StateEventGateEntityData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IStateEventGateEntityData :
		IEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// CheckedState: 'EventGateState' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, none in NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		EventGateState CheckedState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
