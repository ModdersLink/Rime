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
	/// GunSwayData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IGunSwayData :
		IWeaponSwayData
	{
		/// <summary>
		/// The type of GunSwayData.Recoil, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGunSwayRecoilDataSet: 'GunSwayRecoilDataSet' from Casablanca, Glacier, Kingston.<br/>
		/// IList&lt;IGunSwayRecoilData&gt;: 'GunSwayRecoilData[]' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union RecoilUnion(IGunSwayRecoilDataSet, IList<IGunSwayRecoilData>);

		/// <summary>
		/// The type of GunSwayData.CameraRecoil, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICameraRecoilData?: 'CameraRecoilData' from Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union CameraRecoilUnion(ICameraRecoilData?, IDataContainer?);

		/// <summary>
		/// The type of GunSwayData.Modifiers, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IGunSwayModifierData?&gt;: 'GunSwayModifierData[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union ModifiersUnion(IList<IDataContainer?>, IList<IGunSwayModifierData?>);

		/// <remarks>
		/// DispersionAnglesBaked: 'GunSwayDispersionAngleSet[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IGunSwayDispersionAngleSet> DispersionAnglesBaked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StanceChangePenaltiesBaked: 'GunSwayStanceChangePenalty[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IGunSwayStanceChangePenalty> StanceChangePenaltiesBaked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinMaxDispersion: 'GunSwayDispersionSet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Unzoomed: { Standing: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0 } }, Crouching: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } }, Prone: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } } }, Zoomed: { Standing: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0 } }, Crouching: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } }, Prone: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } } } } in Casablanca, { Unzoomed: { Standing: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionStandingSetAggregateReference: { Item: null } }, Crouching: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, Prone: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, GunSwayDispersionStancesAggregateReference: { Item: null } }, Zoomed: { Standing: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionStandingSetAggregateReference: { Item: null } }, Crouching: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, Prone: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, GunSwayDispersionStancesAggregateReference: { Item: null } }, GunSwayDispersionSetAggregateReference: { Item: null } } in Glacier, { Unzoomed: { Standing: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionStandingSetAggregateReference: { Item: null } }, Crouching: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, Prone: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, GunSwayDispersionStancesAggregateReference: { Item: null } }, Zoomed: { Standing: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionStandingSetAggregateReference: { Item: null } }, Crouching: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, Prone: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, GunSwayDispersionStancesAggregateReference: { Item: null } }, GunSwayDispersionSetAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionSet MinMaxDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispersionBehavior: 'GunSwayDispersionMovementSettingsSet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Unzoomed: { Stationary: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 }, MovingJumpingSprinting: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 } }, Zoomed: { Stationary: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 }, MovingJumpingSprinting: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0 } } } in Casablanca, { Unzoomed: { Stationary: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } }, MovingJumpingSprinting: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } }, GunSwayDispersionMovementSettingsAggregateReference: { Item: null } }, Zoomed: { Stationary: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } }, MovingJumpingSprinting: { IncreasePerShot: 0.5, DecreaseCoefficient: 1.8, DecreaseExponent: 0.25, DecreaseOffset: 0.4, FirstShotIncreaseMultiplier: 1.0, FiringDecreaseCoefficient: 1.8, FiringDecreaseExponent: 0.25, FiringDecreaseOffset: 0.4, NotFiringDecreaseCoefficient: 1.8, NotFiringDecreaseExponent: 0.25, NotFiringDecreaseOffset: 0.4, IdleTime: 0.2, IdleDecreaseCoefficient: 1.8, IdleDecreaseExponent: 0.25, IdleDecreaseOffset: 0.4, DistributionExponent: 0.5, UseDispersionAsRecoilOnly: 0, GunSwayDispersionSettingsAggregateReference: { Item: null } }, GunSwayDispersionMovementSettingsAggregateReference: { Item: null } }, GunSwayDispersionMovementSettingsSetAggregateReference: { Item: null } } in Glacier, { Unzoomed: { Stationary: { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 }, MovingJumpingSprinting: { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 }, GunSwayDispersionMovementSettingsAggregateReference: { Item: null } }, Zoomed: { Stationary: { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 }, MovingJumpingSprinting: { GunSwayDispersionSettingsAggregateReference: { Item: null }, IncreasePerShot: 0.5, IdleDecreaseCoefficient: 1.8, IdleTime: 0.2, UseDispersionAsRecoilOnly: 0, DecreaseOffset: 0.4, DecreaseCoefficient: 1.8, DistributionExponent: 0.5, IdleDecreaseOffset: 0.4, DecreaseExponent: 0.25, FirstShotIncreaseMultiplier: 1.0, IdleDecreaseExponent: 0.25 }, GunSwayDispersionMovementSettingsAggregateReference: { Item: null } }, GunSwayDispersionMovementSettingsSetAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionMovementSettingsSet DispersionBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Recoil: 'GunSwayRecoilDataSet' in Casablanca, Glacier, Kingston, 'GunSwayRecoilData[]' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { Unzoomed: { InitialVerticalRecoil: 1.0, VerticalRecoilIncrease: 0.0, VerticalRecoilMin: 0.0, VerticalRecoilMax: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, MaxVerticalRecoil: 20.0, HorizontalRecoilRight: -0.3, HorizontalRecoilLeft: 0.3, MaxHorizontalRecoil: 10.0, RecoilDecreaseFactor: 3.6, RecoilDecreaseExponent: 0.6, RecoilDecreaseNorm: 0.5, RecoilDecreaseOffset: 0.001, RecoilDecreaseTimeExponent: 0.5, RecoilDuration: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilPatternSeed: 0, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0 }, Zoomed: { InitialVerticalRecoil: 1.0, VerticalRecoilIncrease: 0.0, VerticalRecoilMin: 0.0, VerticalRecoilMax: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, MaxVerticalRecoil: 20.0, HorizontalRecoilRight: -0.3, HorizontalRecoilLeft: 0.3, MaxHorizontalRecoil: 10.0, RecoilDecreaseFactor: 3.6, RecoilDecreaseExponent: 0.6, RecoilDecreaseNorm: 0.5, RecoilDecreaseOffset: 0.001, RecoilDecreaseTimeExponent: 0.5, RecoilDuration: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilPatternSeed: 0, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0 } } in Casablanca, { Unzoomed: { UsePolarRecoil: false, RecoilDirection: 0.0, RecoilDirectionVariation: 0.0, RecoilDirectionVariationMultiplier: 1.0, RecoilDirectionVariationMultiplierExponent: 0, RecoilAmount: 1.0, RecoilAmountMultiplier: 1.0, RecoilAmountMultiplierExponent: 0, VerticalRecoilIncrease: 0.0, VerticalRecoilMin: 0.0, VerticalRecoilMax: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, VerticalRecoilMultiplierByOrder: null, MaxVerticalRecoil: 20.0, HorizontalRecoilRight: -0.3, HorizontalRecoilLeft: 0.3, HorizontalRecoilMultiplierByOrder: null, MaxHorizontalRecoil: 10.0, RecoilDecreaseFactor: 3.6, RecoilDecreaseExponent: 0.6, RecoilDecreaseNorm: 0.5, HorizontalRecoilDecreaseMultiplier: 1.0, VerticalRecoilDecreaseMultiplier: 1.0, RecoilDecreaseOffset: 0.001, RecoilDecreaseTimeExponent: 0.5, RecoilDuration: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilPatternSeed: 0, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0, RecoilFadeOutStart: -1.0, RecoilFadeOutEnd: -1.0, RecoilFadeOutFactor: 1.0, GunSwayRecoilDataAggregateReference: { Item: null } }, Zoomed: { UsePolarRecoil: false, RecoilDirection: 0.0, RecoilDirectionVariation: 0.0, RecoilDirectionVariationMultiplier: 1.0, RecoilDirectionVariationMultiplierExponent: 0, RecoilAmount: 1.0, RecoilAmountMultiplier: 1.0, RecoilAmountMultiplierExponent: 0, VerticalRecoilIncrease: 0.0, VerticalRecoilMin: 0.0, VerticalRecoilMax: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, VerticalRecoilMultiplierByOrder: null, MaxVerticalRecoil: 20.0, HorizontalRecoilRight: -0.3, HorizontalRecoilLeft: 0.3, HorizontalRecoilMultiplierByOrder: null, MaxHorizontalRecoil: 10.0, RecoilDecreaseFactor: 3.6, RecoilDecreaseExponent: 0.6, RecoilDecreaseNorm: 0.5, HorizontalRecoilDecreaseMultiplier: 1.0, VerticalRecoilDecreaseMultiplier: 1.0, RecoilDecreaseOffset: 0.001, RecoilDecreaseTimeExponent: 0.5, RecoilDuration: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilPatternSeed: 0, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0, RecoilFadeOutStart: -1.0, RecoilFadeOutEnd: -1.0, RecoilFadeOutFactor: 1.0, GunSwayRecoilDataAggregateReference: { Item: null } }, GunSwayRecoilDataSetAggregateReference: { Item: null } } in Glacier, { Unzoomed: { VerticalRecoilMultiplierByOrder: null, GunSwayRecoilDataAggregateReference: { Item: null }, HorizontalRecoilMultiplierByOrder: null, VerticalRecoilMax: 0.0, VerticalRecoilMin: 0.0, HorizontalRecoilLeft: 0.3, VerticalRecoilIncrease: 0.0, RecoilDecreaseOffset: 0.001, MaxHorizontalRecoil: 10.0, InitialVerticalRecoil: 1.0, RecoilDecreaseExponent: 0.6, RecoilDecreaseTimeExponent: 0.5, RecoilPatternSeed: 0, MaxVerticalRecoil: 20.0, RecoilDecreaseFactor: 3.6, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilDuration: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, HorizontalRecoilRight: -0.3, RecoilDecreaseNorm: 0.5 }, Zoomed: { VerticalRecoilMultiplierByOrder: null, GunSwayRecoilDataAggregateReference: { Item: null }, HorizontalRecoilMultiplierByOrder: null, VerticalRecoilMax: 0.0, VerticalRecoilMin: 0.0, HorizontalRecoilLeft: 0.3, VerticalRecoilIncrease: 0.0, RecoilDecreaseOffset: 0.001, MaxHorizontalRecoil: 10.0, InitialVerticalRecoil: 1.0, RecoilDecreaseExponent: 0.6, RecoilDecreaseTimeExponent: 0.5, RecoilPatternSeed: 0, MaxVerticalRecoil: 20.0, RecoilDecreaseFactor: 3.6, RecoilPatternMultiplierYaw: 0.0, RecoilPatternMultiplierPitch: 0.0, ShootingRecoilDecreaseScale: 1.0, RecoilDuration: 0.0, FirstShotMultiplierVerticalRecoil: 1.0, HorizontalRecoilRight: -0.3, RecoilDecreaseNorm: 0.5 } } in Kingston.<br/>
		/// </remarks>
		RecoilUnion Recoil
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionPenalties: 'GunSwaySuppressionSettingsZoomTypes' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { Unzoomed: { AbsolutePenalties: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } }, RelativePenalties: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } }, Zoomed: { AbsolutePenalties: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } }, RelativePenalties: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } }, UnzoomedWithThreshold: { AbsolutePenalties: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } }, RelativePenalties: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } }, ZoomedWithThreshold: { AbsolutePenalties: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } }, RelativePenalties: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } }, SuppressionThresholdLevel: 1.0 } in Casablanca, { ZoomedWithThreshold: { AbsolutePenalties: { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } }, Unzoomed: { AbsolutePenalties: { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } }, Zoomed: { AbsolutePenalties: { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } }, UnzoomedWithThreshold: { AbsolutePenalties: { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } }, SuppressionThresholdLevel: 1.0 } in Glacier, { ZoomedWithThreshold: { AbsolutePenalties: { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } }, Unzoomed: { AbsolutePenalties: { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } }, Zoomed: { AbsolutePenalties: { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } }, UnzoomedWithThreshold: { AbsolutePenalties: { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } }, SuppressionThresholdLevel: 1.0 } in Kingston.<br/>
		/// </remarks>
		IGunSwaySuppressionSettingsZoomTypes SuppressionPenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StanceChangePenalties: 'GunSwayStanceChangePenalties' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Blittable in Kingston.<br/>
		/// Default: { Unzoomed: { StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 } }, Zoomed: { StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 } } } in Casablanca, { Unzoomed: { StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, GunSwayStanceChangePenaltySetAggregateReference: { Item: null } }, Zoomed: { StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, GunSwayStanceChangePenaltySetAggregateReference: { Item: null } }, GunSwayStanceChangePenaltiesAggregateReference: { Item: null } } in Glacier, { Unzoomed: { ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0 } }, Zoomed: { ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0 } } } in Kingston.<br/>
		/// </remarks>
		IGunSwayStanceChangePenalties StanceChangePenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierUnlocks: 'GunSwayModifierUnlock[]' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IGunSwayModifierUnlock> ModifierUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRecoilWhenZoomedAmount: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float CameraRecoilWhenZoomedAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRecoil: 'CameraRecoilData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		CameraRecoilUnion CameraRecoil
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stand: 'GunSwayStandData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, VaultingSmallObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, VaultingMediumObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, VaultingSmallObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, VaultingMediumObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } } } in Incom, Tunguska, Walrus, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, VaultingSmallObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, VaultingMediumObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, VaultingSmallObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, VaultingMediumObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in NFS12, { NoZoom: { Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, VaultingMediumObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, InAir: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, VaultingSmallObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } }, Zoom: { Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, VaultingMediumObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, InAir: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, VaultingSmallObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } } } in PVZGW3, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, VaultingSmallObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, VaultingMediumObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Jumping: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Sprinting: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, VaultingSmallObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, VaultingMediumObject: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in Warsaw.<br/>
		/// </remarks>
		IGunSwayStandData Stand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Crouch: 'GunSwayCrouchProneData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } } } in Incom, Tunguska, Walrus, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in NFS12, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in Warsaw.<br/>
		/// </remarks>
		IGunSwayCrouchProneData Crouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prone: 'GunSwayCrouchProneData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } } } in Incom, Tunguska, Walrus, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in NFS12, { NoZoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } }, Zoom: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } } in Warsaw.<br/>
		/// </remarks>
		IGunSwayCrouchProneData Prone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneToCrouch: 'GunSwayStanceTransition' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, CoolDown: 0.0 } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, CoolDown: 0.0 } in Incom, Tunguska, Walrus, Warsaw, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, CoolDown: 0.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayStanceTransition ProneToCrouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneToStand: 'GunSwayStanceTransition' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, CoolDown: 0.0 } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, CoolDown: 0.0 } in Incom, Tunguska, Walrus, Warsaw, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, CoolDown: 0.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayStanceTransition ProneToStand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchToProne: 'GunSwayStanceTransition' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, CoolDown: 0.0 } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, CoolDown: 0.0 } in Incom, Tunguska, Walrus, Warsaw, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, CoolDown: 0.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayStanceTransition CrouchToProne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchToStand: 'GunSwayStanceTransition' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, CoolDown: 0.0 } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, CoolDown: 0.0 } in Incom, Tunguska, Walrus, Warsaw, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, CoolDown: 0.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayStanceTransition CrouchToStand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StandToProne: 'GunSwayStanceTransition' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, CoolDown: 0.0 } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, CoolDown: 0.0 } in Incom, Tunguska, Walrus, Warsaw, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, CoolDown: 0.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayStanceTransition StandToProne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StandToCrouch: 'GunSwayStanceTransition' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, CoolDown: 0.0 } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, CoolDown: 0.0 } in Incom, Tunguska, Walrus, Warsaw, { MaxPenaltyValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, CoolDown: 0.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayStanceTransition StandToCrouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionModifierUnzoomed: 'GunSwayStanceZoomModifierData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, MovingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, SprintingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, FirstShotRecoilMod: 1.0, LagYawMod: 0.0, LagPitchMod: 0.0 } in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, { DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 }, MovingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 }, SprintingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 }, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, RecoilAngleOffset: 0.0, FirstShotRecoilMod: 1.0, RecoilAmplitudeDecreaseFactorMod: 1.0 } in Incom, Tunguska, Walrus, { DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 0.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, LagYawMod: 1.0, LagPitchMod: 1.0 } in NFS12, { RecoilMod: { RecoilAmplitudeMaxModifier: 1.0, RecoilAmplitudeIncPerShotModifier: 1.0, HorizontalRecoilAmplitudeIncPerShotMaxModifier: 1.0, HorizontalRecoilAmplitudeIncPerShotMinModifier: 1.0, HorizontalRecoilAmplitudeMaxModifier: 1.0, RecoilAmplitudeDecreaseFactorModifier: 1.0 }, MovingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, SprintingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, FirstShotRecoilMod: 1.0, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, LagYawMod: 0.0, LagPitchMod: 0.0 } in PVZGW3, { DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 0.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, LagYawMod: 0.0, LagPitchMod: 0.0 } in Venice.<br/>
		/// </remarks>
		IGunSwayStanceZoomModifierData SuppressionModifierUnzoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionModifierZoomed: 'GunSwayStanceZoomModifierData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, MovingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, SprintingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, FirstShotRecoilMod: 1.0, LagYawMod: 0.0, LagPitchMod: 0.0 } in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, { DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 }, MovingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 }, SprintingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 }, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, RecoilAngleOffset: 0.0, FirstShotRecoilMod: 1.0, RecoilAmplitudeDecreaseFactorMod: 1.0 } in Incom, Tunguska, Walrus, { DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 0.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, LagYawMod: 1.0, LagPitchMod: 1.0 } in NFS12, { RecoilMod: { RecoilAmplitudeMaxModifier: 1.0, RecoilAmplitudeIncPerShotModifier: 1.0, HorizontalRecoilAmplitudeIncPerShotMaxModifier: 1.0, HorizontalRecoilAmplitudeIncPerShotMinModifier: 1.0, HorizontalRecoilAmplitudeMaxModifier: 1.0, RecoilAmplitudeDecreaseFactorModifier: 1.0 }, MovingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, SprintingDispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, FirstShotRecoilMod: 1.0, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, LagYawMod: 0.0, LagPitchMod: 0.0 } in PVZGW3, { DispersionMod: { MinAngleModifier: 1.0, MaxAngleModifier: 0.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 }, RecoilMagnitudeMod: 1.0, RecoilAngleMod: 1.0, LagYawMod: 0.0, LagPitchMod: 0.0 } in Venice.<br/>
		/// </remarks>
		IGunSwayStanceZoomModifierData SuppressionModifierZoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeviationScaleFactorZoom: 'Float32' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DeviationScaleFactorZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameplayDeviationScaleFactorZoom: 'Float32' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float GameplayDeviationScaleFactorZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeviationScaleFactorNoZoom: 'Float32' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DeviationScaleFactorNoZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameplayDeviationScaleFactorNoZoom: 'Float32' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float GameplayDeviationScaleFactorNoZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShootingRecoilDecreaseScale: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.1 in Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ShootingRecoilDecreaseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstShotRecoilMultiplier: 'Float32' in Contact, Havana, Incom, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FirstShotRecoilMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomChangePenalties: 'GunSwayZoomChangePenalties' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ToZoom: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, FromZoom: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, GunSwayZoomChangePenaltiesAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IGunSwayZoomChangePenalties ZoomChangePenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5b6caeda: '_type_0x038e6367' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { StationaryIndex: 0, _field_0xfdc3ebd3: null, MovingIndex: 0, _field_0xd9d776d4: null, _field_0x62694562: { Item: null } } in Glacier.<br/>
		/// </remarks>
		I_type_0x038e6367 _field_0x5b6caeda
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnzoomedMinAnglesArray: 'UnzoomedMinAnglesArray' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IUnzoomedMinAnglesArray? UnzoomedMinAnglesArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnzoomedMinAnglesArrayIndex: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint UnzoomedMinAnglesArrayIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StationaryZoomedMinAnglesArray: 'ZoomedMinAnglesArray' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IZoomedMinAnglesArray? StationaryZoomedMinAnglesArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StationaryZoomedMinAnglesArrayIndex: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint StationaryZoomedMinAnglesArrayIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingZoomedMinAnglesArray: 'ZoomedMinAnglesArray' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IZoomedMinAnglesArray? MovingZoomedMinAnglesArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingZoomedMinAnglesArrayIndex: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint MovingZoomedMinAnglesArrayIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinMaxAngleModifiers: 'GunSwayDispersionSetModifierUnlock[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGunSwayDispersionSetModifierUnlock> MinMaxAngleModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnzoomedMinAngleIndexModifiers: 'GunSwayUnzoomedMinAngleIndexModifierUnlock[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGunSwayUnzoomedMinAngleIndexModifierUnlock> UnzoomedMinAngleIndexModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StationaryZoomedMinAngleIndexModifiers: 'GunSwayStationaryZoomedMinAngleIndexModifierUnlock[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGunSwayStationaryZoomedMinAngleIndexModifierUnlock> StationaryZoomedMinAngleIndexModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingZoomedMinAngleIndexModifiers: 'GunSwayMovingZoomedMinAngleIndexModifierUnlock[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGunSwayMovingZoomedMinAngleIndexModifierUnlock> MovingZoomedMinAngleIndexModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispersionBehaviorModifiers: 'GunSwayDispersionBehaviorSetModifierUnlock[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGunSwayDispersionBehaviorSetModifierUnlock> DispersionBehaviorModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4d248d91: '_type_0x7693becb[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x7693becb> _field_0x4d248d91
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilModifiers: 'GunSwayRecoilSetModifierUnlock[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGunSwayRecoilSetModifierUnlock> RecoilModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRecoilDataModifiers: 'GunSwayCameraRecoilModifierUnlock[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGunSwayCameraRecoilModifierUnlock> CameraRecoilDataModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRecoilAmount: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float CameraRecoilAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleCameraRecoilWhenZoomedAmount: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float IdleCameraRecoilWhenZoomedAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleCameraRecoilWhenZoomedAmountSwitchTime: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float IdleCameraRecoilWhenZoomedAmountSwitchTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRecoilUseTimeSinceLastShot: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool CameraRecoilUseTimeSinceLastShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa41bb0e4: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float _field_0xa41bb0e4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayDataAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dispersion: 'GunSwayDispersionData[]' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IGunSwayDispersionData> Dispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StanceTransitionDispersion: 'GunSwayStanceTransition[]' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IGunSwayStanceTransition> StanceTransitionDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionDispersionModifiers: 'GunSwayDispersionModData[]' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IGunSwayDispersionModData> SuppressionDispersionModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionRecoilModifiers: 'GunSwayRecoilModData[]' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IGunSwayRecoilModData> SuppressionRecoilModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstShotNoZoomDispersionMultiplier: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float FirstShotNoZoomDispersionMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstShotZoomDispersionMultiplier: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float FirstShotZoomDispersionMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerOfDispersionRandom: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 0.5 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float PowerOfDispersionRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumPowerRequiredToFire: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MinimumPowerRequiredToFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRecoilWhenZoomed: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: true in Incom, Walrus, false in Tunguska.<br/>
		/// </remarks>
		bool CameraRecoilWhenZoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifiers: 'DataContainer[]' in MOHW, 'GunSwayModifierData[]' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		ModifiersUnion Modifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
