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
	/// GunSwayRecoilDataSet, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwayRecoilDataSet
	{
		/// <remarks>
		/// Unzoomed: 'GunSwayRecoilData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { InitialVerticalRecoil: 1.0, VerticalRecoilIncrease: 0.0, VerticalRecoilMin: 0.0, VerticalRecoilMax: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, MaxVerticalRecoil: 20.0, HorizontalRecoilRight: -0.3, HorizontalRecoilLeft: 0.3, MaxHorizontalRecoil: 10.0, RecoilDecreaseFactor: 3.6, RecoilDecreaseExponent: 0.6, RecoilDecreaseNorm: 0.5, RecoilDecreaseOffset: 0.001, RecoilDecreaseTimeExponent: 0.5, RecoilDuration: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilPatternSeed: 0, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0 } in Casablanca, { UsePolarRecoil: false, RecoilDirection: 0.0, RecoilDirectionVariation: 0.0, RecoilDirectionVariationMultiplier: 1.0, RecoilDirectionVariationMultiplierExponent: 0, RecoilAmount: 1.0, RecoilAmountMultiplier: 1.0, RecoilAmountMultiplierExponent: 0, VerticalRecoilIncrease: 0.0, VerticalRecoilMin: 0.0, VerticalRecoilMax: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, VerticalRecoilMultiplierByOrder: null, MaxVerticalRecoil: 20.0, HorizontalRecoilRight: -0.3, HorizontalRecoilLeft: 0.3, HorizontalRecoilMultiplierByOrder: null, MaxHorizontalRecoil: 10.0, RecoilDecreaseFactor: 3.6, RecoilDecreaseExponent: 0.6, RecoilDecreaseNorm: 0.5, HorizontalRecoilDecreaseMultiplier: 1.0, VerticalRecoilDecreaseMultiplier: 1.0, RecoilDecreaseOffset: 0.001, RecoilDecreaseTimeExponent: 0.5, RecoilDuration: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilPatternSeed: 0, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0, RecoilFadeOutStart: -1.0, RecoilFadeOutEnd: -1.0, RecoilFadeOutFactor: 1.0, GunSwayRecoilDataAggregateReference: { Item: null } } in Glacier, { VerticalRecoilMultiplierByOrder: null, GunSwayRecoilDataAggregateReference: { Item: null }, HorizontalRecoilMultiplierByOrder: null, VerticalRecoilMax: 0.0, VerticalRecoilMin: 0.0, HorizontalRecoilLeft: 0.3, VerticalRecoilIncrease: 0.0, RecoilDecreaseOffset: 0.001, MaxHorizontalRecoil: 10.0, InitialVerticalRecoil: 1.0, RecoilDecreaseExponent: 0.6, RecoilDecreaseTimeExponent: 0.5, RecoilPatternSeed: 0, MaxVerticalRecoil: 20.0, RecoilDecreaseFactor: 3.6, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilDuration: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, HorizontalRecoilRight: -0.3, RecoilDecreaseNorm: 0.5 } in Kingston.<br/>
		/// </remarks>
		IGunSwayRecoilData Unzoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoomed: 'GunSwayRecoilData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { InitialVerticalRecoil: 1.0, VerticalRecoilIncrease: 0.0, VerticalRecoilMin: 0.0, VerticalRecoilMax: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, MaxVerticalRecoil: 20.0, HorizontalRecoilRight: -0.3, HorizontalRecoilLeft: 0.3, MaxHorizontalRecoil: 10.0, RecoilDecreaseFactor: 3.6, RecoilDecreaseExponent: 0.6, RecoilDecreaseNorm: 0.5, RecoilDecreaseOffset: 0.001, RecoilDecreaseTimeExponent: 0.5, RecoilDuration: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilPatternSeed: 0, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0 } in Casablanca, { UsePolarRecoil: false, RecoilDirection: 0.0, RecoilDirectionVariation: 0.0, RecoilDirectionVariationMultiplier: 1.0, RecoilDirectionVariationMultiplierExponent: 0, RecoilAmount: 1.0, RecoilAmountMultiplier: 1.0, RecoilAmountMultiplierExponent: 0, VerticalRecoilIncrease: 0.0, VerticalRecoilMin: 0.0, VerticalRecoilMax: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, VerticalRecoilMultiplierByOrder: null, MaxVerticalRecoil: 20.0, HorizontalRecoilRight: -0.3, HorizontalRecoilLeft: 0.3, HorizontalRecoilMultiplierByOrder: null, MaxHorizontalRecoil: 10.0, RecoilDecreaseFactor: 3.6, RecoilDecreaseExponent: 0.6, RecoilDecreaseNorm: 0.5, HorizontalRecoilDecreaseMultiplier: 1.0, VerticalRecoilDecreaseMultiplier: 1.0, RecoilDecreaseOffset: 0.001, RecoilDecreaseTimeExponent: 0.5, RecoilDuration: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilPatternSeed: 0, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0, RecoilFadeOutStart: -1.0, RecoilFadeOutEnd: -1.0, RecoilFadeOutFactor: 1.0, GunSwayRecoilDataAggregateReference: { Item: null } } in Glacier, { VerticalRecoilMultiplierByOrder: null, GunSwayRecoilDataAggregateReference: { Item: null }, HorizontalRecoilMultiplierByOrder: null, VerticalRecoilMax: 0.0, VerticalRecoilMin: 0.0, HorizontalRecoilLeft: 0.3, VerticalRecoilIncrease: 0.0, RecoilDecreaseOffset: 0.001, MaxHorizontalRecoil: 10.0, InitialVerticalRecoil: 1.0, RecoilDecreaseExponent: 0.6, RecoilDecreaseTimeExponent: 0.5, RecoilPatternSeed: 0, MaxVerticalRecoil: 20.0, RecoilDecreaseFactor: 3.6, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilDuration: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, HorizontalRecoilRight: -0.3, RecoilDecreaseNorm: 0.5 } in Kingston.<br/>
		/// </remarks>
		IGunSwayRecoilData Zoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayRecoilDataSetAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayRecoilDataSetAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
