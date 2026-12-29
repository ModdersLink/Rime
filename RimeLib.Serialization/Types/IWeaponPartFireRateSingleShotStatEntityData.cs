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
	/// WeaponPartFireRateSingleShotStatEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireRateSingleShotStatEntityData :
		IWeaponPartFireRateBaseEntityData
	{
		/// <summary>
		/// The type of WeaponPartFireRateSingleShotStatEntityData.FireRateData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireRateData_SingleShot?: 'FireRateData_SingleShot' from Beyond.<br/>
		/// IDylanFireRateData_SingleShot?: 'DylanFireRateData_SingleShot' from Morrison.<br/>
		/// </remarks>
		public union FireRateDataUnion(IFireRateData_SingleShot?, IDylanFireRateData_SingleShot?);

		/// <remarks>
		/// FireRateData: 'FireRateData_SingleShot' in Beyond, 'DylanFireRateData_SingleShot' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		FireRateDataUnion FireRateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
