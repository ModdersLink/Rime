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
	/// WeaponPartFireRateAutoStatEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireRateAutoStatEntityData :
		IWeaponPartFireRateBaseEntityData
	{
		/// <summary>
		/// The type of WeaponPartFireRateAutoStatEntityData.FireRateData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireRateData_Auto?: 'FireRateData_Auto' from Beyond.<br/>
		/// IDylanFireRateData_Auto?: 'DylanFireRateData_Auto' from Morrison.<br/>
		/// </remarks>
		public union FireRateDataUnion(IFireRateData_Auto?, IDylanFireRateData_Auto?);

		/// <remarks>
		/// FireRateData: 'FireRateData_Auto' in Beyond, 'DylanFireRateData_Auto' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		FireRateDataUnion FireRateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
