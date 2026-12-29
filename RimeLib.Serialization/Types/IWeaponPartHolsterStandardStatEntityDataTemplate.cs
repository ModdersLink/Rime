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
	/// WeaponPartHolsterStandardStatEntityDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartHolsterStandardStatEntityDataTemplate :
		ITemplate
	{
		/// <summary>
		/// The type of WeaponPartHolsterStandardStatEntityDataTemplate.HolsterData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IHolsterData_Standard?: 'HolsterData_Standard' from Beyond.<br/>
		/// IDylanHolsterData_Standard?: 'DylanHolsterData_Standard' from Morrison.<br/>
		/// </remarks>
		public union HolsterDataUnion(IHolsterData_Standard?, IDylanHolsterData_Standard?);

		/// <remarks>
		/// HolsterData: 'HolsterData_Standard' in Beyond, 'DylanHolsterData_Standard' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		HolsterDataUnion HolsterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasHolsterData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasHolsterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
