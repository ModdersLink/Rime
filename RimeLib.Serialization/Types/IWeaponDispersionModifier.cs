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
	/// WeaponDispersionModifier, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponDispersionModifier :
		IWeaponModifierDynamicBase,
		IWeaponModifierBase
	{
		/// <remarks>
		/// HorizontalModifier: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float HorizontalModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalModifier: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float VerticalModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncreasePerShot: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: -1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float IncreasePerShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreasePerSecond: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: -1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float DecreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniformStandDispersion: 'UniformDispersionData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { NumInnerCirclesForUniformDispersion: 0, NumSubdividesForUniformDispersion: 0, EnableUniformDispersion: false } in Glacier.<br/>
		/// </remarks>
		IUniformDispersionData UniformStandDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniformCrouchDispersion: 'UniformDispersionData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { NumInnerCirclesForUniformDispersion: 0, NumSubdividesForUniformDispersion: 0, EnableUniformDispersion: false } in Glacier.<br/>
		/// </remarks>
		IUniformDispersionData UniformCrouchDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniformProneDispersion: 'UniformDispersionData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { NumInnerCirclesForUniformDispersion: 0, NumSubdividesForUniformDispersion: 0, EnableUniformDispersion: false } in Glacier.<br/>
		/// </remarks>
		IUniformDispersionData UniformProneDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncreasePerShotMultiplier: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float IncreasePerShotMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreasePerSecondMultiplier: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float DecreasePerSecondMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponDispersionModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponDispersionModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
