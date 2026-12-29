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
	/// WeaponPartAmmoStandardStatEntityDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartAmmoStandardStatEntityDataTemplate :
		ITemplate
	{
		/// <summary>
		/// The type of WeaponPartAmmoStandardStatEntityDataTemplate.AmmoData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAmmoData_Standard?: 'AmmoData_Standard' from Beyond.<br/>
		/// IDylanAmmoData_Standard?: 'DylanAmmoData_Standard' from Morrison.<br/>
		/// </remarks>
		public union AmmoDataUnion(IAmmoData_Standard?, IDylanAmmoData_Standard?);

		/// <remarks>
		/// AmmoData: 'AmmoData_Standard' in Beyond, 'DylanAmmoData_Standard' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		AmmoDataUnion AmmoData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAmmoData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasAmmoData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
