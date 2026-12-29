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
	/// WeaponZeroingModifier, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponZeroingModifier :
		IWeaponModifierBase,
		IWeaponModifierDynamicBase
	{
		/// <remarks>
		/// Modes: 'WeaponZeroingEntry[]' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IWeaponZeroingEntry> Modes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultZeroingDistance: 'Float32' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 100.0 in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		float DefaultZeroingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x503c0ef4: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x503c0ef4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponZeroingModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponZeroingModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
