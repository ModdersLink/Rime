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
	/// WaterAmbientFoamEffectSpawner, declared in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWaterAmbientFoamEffectSpawner
	{
		/// <remarks>
		/// Effect: 'EffectBlueprint' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IEffectBlueprint? Effect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalVelocityScale: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float VerticalVelocityScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarDistance: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 16.0 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FarDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoolDownTime: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CoolDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalVelocityScale: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 2.0 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float HorizontalVelocityScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Threshold: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.2 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Randomness: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.5 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Randomness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearDistance: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, DAI, Excalibur, Glacier, Havana, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float NearDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
