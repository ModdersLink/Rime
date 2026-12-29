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
	/// LocatorComponentData, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ILocatorComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// Realm: 'Realm' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier, none in Venice.<br/>
		/// Default: 2 in Beyond, Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsUsedAsLinkTarget: 'Boolean' in Beyond, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Beyond, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsUsedAsLinkTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
