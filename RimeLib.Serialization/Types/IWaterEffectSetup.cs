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
	/// WaterEffectSetup, declared in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWaterEffectSetup :
		IAsset
	{
		/// <remarks>
		/// AmbientEffects: 'WaterAmbientFoamEffectSpawner[]' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IWaterAmbientFoamEffectSpawner> AmbientEffects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
