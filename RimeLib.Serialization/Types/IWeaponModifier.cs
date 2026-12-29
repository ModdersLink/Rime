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
	/// WeaponModifier, declared in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Kingston, NFS12, Venice, Blittable | ValueType in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponModifier
	{
		/// <remarks>
		/// Core: 'WeaponModifierCore' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { DummyToMakeFrostEDcompile: 0 } in Casablanca.<br/>
		/// </remarks>
		IWeaponModifierCore Core
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dummy2ToMakeFrostEDcompile: 'Int32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int Dummy2ToMakeFrostEDcompile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// core: 'WeaponModifierCore' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { DummyToMakeFrostEDcompile: 0 } in Kingston.<br/>
		/// </remarks>
		IWeaponModifierCore core
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DummyToMakeFrostEDcompile: 'Int32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		int DummyToMakeFrostEDcompile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
