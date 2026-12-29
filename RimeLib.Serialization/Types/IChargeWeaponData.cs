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
	/// ChargeWeaponData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IChargeWeaponData :
		IStarshipWeaponData
	{
		/// <remarks>
		/// LightSetupOnCharge: 'WeaponLightSetupData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IWeaponLightSetupData? LightSetupOnCharge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
