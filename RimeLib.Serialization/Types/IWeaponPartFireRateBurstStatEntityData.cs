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
	/// WeaponPartFireRateBurstStatEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireRateBurstStatEntityData :
		IWeaponPartFireRateBaseEntityData
	{
		/// <summary>
		/// The type of WeaponPartFireRateBurstStatEntityData.FireRateData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireRateData_Burst?: 'FireRateData_Burst' from Beyond.<br/>
		/// IDylanFireRateData_Burst?: 'DylanFireRateData_Burst' from Morrison.<br/>
		/// </remarks>
		public union FireRateDataUnion(IFireRateData_Burst?, IDylanFireRateData_Burst?);

		/// <remarks>
		/// FireRateData: 'FireRateData_Burst' in Beyond, 'DylanFireRateData_Burst' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		FireRateDataUnion FireRateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
