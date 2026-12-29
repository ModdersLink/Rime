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
	/// WeaponPartFireRateChargeStatEntityDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireRateChargeStatEntityDataTemplate :
		ITemplate
	{
		/// <summary>
		/// The type of WeaponPartFireRateChargeStatEntityDataTemplate.FireRateData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireRateData_Charge?: 'FireRateData_Charge' from Beyond.<br/>
		/// IDylanFireRateData_Charge?: 'DylanFireRateData_Charge' from Morrison.<br/>
		/// </remarks>
		public union FireRateDataUnion(IFireRateData_Charge?, IDylanFireRateData_Charge?);

		/// <remarks>
		/// FireRateData: 'FireRateData_Charge' in Beyond, 'DylanFireRateData_Charge' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		FireRateDataUnion FireRateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFireRateData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasFireRateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
