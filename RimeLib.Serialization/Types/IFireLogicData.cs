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
	/// FireLogicData, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IFireLogicData
	{
		/// <summary>
		/// The type of FireLogicData.FireInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston, PVZGW3.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union FireInputActionUnion(int, EntryInputAction, EntryInputActionEnum);

		/// <summary>
		/// The type of FireLogicData.ReloadInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston, PVZGW3.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union ReloadInputActionUnion(int, EntryInputAction, EntryInputActionEnum);

		/// <summary>
		/// The type of FireLogicData.CycleFireModeInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston, PVZGW3.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union CycleFireModeInputActionUnion(int, EntryInputAction, EntryInputActionEnum);

		/// <summary>
		/// The type of FireLogicData.FireLogicTypeArray, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;FireLogicType&gt;: 'FireLogicType[]' from Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from MOHW.<br/>
		/// </remarks>
		public union FireLogicTypeArrayUnion(IList<FireLogicType>, IList<int>);

		/// <summary>
		/// The type of FireLogicData.PrimingFireInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from PVZGW1, PVZGW2.<br/>
		/// EntryInputAction: 'EntryInputAction' from PVZGW3.<br/>
		/// </remarks>
		public union PrimingFireInputActionUnion(int, EntryInputAction);

		/// <remarks>
		/// HoldAndRelease: 'HoldAndReleaseData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, DAI, Glacier, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, PVZGW3, Venice.<br/>
		/// Default: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true, PreciseReplicatedPowerModifier: false, SecondaryActionCancelHoldAndRelease: false, OnlyTriggerPrimaryFireIfReleasedBeforeDelay: false, OnlyTriggerPrimaryFireIfHeldUntilEnd: false, TriggerSecondaryFireWhenMaxHoldTimePass: false } in Casablanca, { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true } in Contact, DAI, Havana, Jupiter, NFS12, Pamplona, Venice, Warsaw, { MaxHoldTime: 10.0, MaxPowerModifier: 2.0, _field_0x690c9dd7: -1.0, MinPowerModifier: 1.0, KilledHoldingPowerModifier: 0.0, BinaryPowerModifierThreshold: 0.1, PowerIncreasePerSecond: 0.1, Delay: 0.0, UseBinaryPowerModifier: false, OnlyTriggerPrimaryFireIfReleasedBeforeDelay: false, TriggerSecondaryFireWhenMaxHoldTimePass: false, OnlyTriggerPrimaryFireIfHeldUntilEnd: false, ForceFireWhenKilledHolding: true, SecondaryActionCancelHoldAndRelease: false } in Glacier, { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true, PreciseReplicatedPowerModifier: false, SecondaryActionCancelHoldAndRelease: false, HoldAndReleaseWhenZooming: false, HoldUntilFireRelease: true } in Incom, Walrus, { MaxHoldTime: 10.0, KilledHoldingPowerModifier: 0.0, PowerIncreasePerSecond: 0.1, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, Delay: 0.0, ForceFireWhenKilledHolding: true, OnlyTriggerPrimaryFireIfHeldUntilEnd: false, OnlyTriggerPrimaryFireIfReleasedBeforeDelay: false, SecondaryActionCancelHoldAndRelease: false, TriggerSecondaryFireWhenMaxHoldTimePass: false, PreciseReplicatedPowerModifier: false } in Kingston, { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ChargeDelay: 0.0, ForceFireWhenKilledHolding: true } in PVZGW1, PVZGW2, { CancelInputActions: null, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, MaxHoldTime: 10.0, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ChargeDelay: 0.0, FireOnTriggerRelease: true, WaitForTriggerReleaseToCharge: false } in PVZGW3, { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true, PreciseReplicatedPowerModifier: false, SecondaryActionCancelHoldAndRelease: false } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IHoldAndReleaseData HoldAndRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoltAction: 'BoltActionData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Contact, DAI, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { BoltActionDelay: 0.5, SuppressionBoltActionDelay: 0.0, BoltActionTime: 1.0, BoltActionTimeCompletedFraction: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true, TriggerBoltActionWhenOutOfAmmo: false } in Casablanca, { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true } in Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Venice, Walrus, Warsaw, Whiteshark, { BoltActionDelay: 0.5, SuppressionBoltActionDelay: 0.0, BoltActionTime: 1.0, BoltActionTimeCompletedFraction: 1.0, BoltActionTimeCompletedFractionZoom: 1.0, BoltActionSpeed: 1.0, HoldBoltActionUntilFireRelease: true, _field_0xdbfa8aaf: false, _field_0x168e57d5: true, _field_0x65310f94: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, _field_0xa60870ff: true, _field_0x3ff462cc: true, TriggerBoltActionWhenOutOfAmmo: false, ChamberReloadExtractsUnspent: false, BoltActionDataAggregateReference: { Item: null } } in Glacier, { BoltActionSpeed: 1.0, BoltActionDelay: 0.5, SuppressionBoltActionDelay: 0.0, BoltActionTime: 1.0, BoltActionTimeCompletedFraction: 1.0, ReturnToZoomAfterBoltAction: true, HoldBoltActionUntilFireRelease: true, UnZoomOnBoltAction: true, TriggerBoltActionWhenOutOfAmmo: false, ForceBoltActionOnFireTrigger: false, HoldBoltActionUntilZoomRelease: true } in Kingston, { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: false, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true } in NFS12, { BoltActionTime: 1.0, BoltActionDelay: 0.5, HoldBoltActionUntilFireRelease: true, ForceBoltActionOnFireTrigger: false, HoldBoltActionUntilZoomRelease: true, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true } in PVZGW3, { BoltActionDelay: 0.5, BoltActionTime: 1.0, BoltActionTimeCompletedFraction: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true, TriggerBoltActionWhenOutOfAmmo: false } in Tunguska.<br/>
		/// </remarks>
		IBoltActionData BoltAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Recoil: 'RecoilData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Contact, DAI, Glacier, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, MaxRecoilPositionOffsetX: 0.0, MinRecoilPositionOffsetX: 0.0, MaxRecoilPositionOffsetY: 0.0, MinRecoilPositionOffsetY: 0.0, MaxRecoilPositionOffsetZ: 0.0, MinRecoilPositionOffsetZ: 0.0, RecoilFollowsDispersion: true } in Casablanca, { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true } in Contact, DAI, Havana, Incom, Jupiter, NFS12, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { MaxRecoilAngleX: 0.0, MaxRecoilPositionOffsetX: 0.0, MaxRecoilAngleY: 0.0, MaxRecoilPositionOffsetZ: 0.0, MaxRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilAngleX: 0.0, MinRecoilPositionOffsetZ: 0.0, MaxRecoilPositionOffsetY: 0.0, MinRecoilPositionOffsetX: 0.0, MinRecoilAngleZ: 0.0, MinRecoilPositionOffsetY: 0.0, MinRecoilAngleY: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true } in Glacier, { MinRecoilPositionOffsetX: 0.0, MaxRecoilAngleX: 0.0, MaxRecoilPositionOffsetZ: 0.0, MinRecoilAngleX: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, MinRecoilPositionOffsetZ: 0.0, MaxRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilPositionOffsetY: 0.0, MaxRecoilPositionOffsetY: 0.0, MinRecoilAngleY: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilPositionOffsetX: 0.0, RecoilFollowsDispersion: true } in Kingston, { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilRecoveryTime: 0.01, RecoilFollowsDispersion: true } in PVZGW1, PVZGW2, { MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MaxRecoilFov: 0.0, MaxRecoilAngleX: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MinRecoilFov: 0.0, RecoilRecoveryTime: 0.01 } in PVZGW3.<br/>
		/// </remarks>
		IRecoilData Recoil
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireInputAction: 'Int32' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 'EntryInputAction' in Glacier, Kingston, PVZGW3, 'EntryInputActionEnum' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: 1018135856 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 7 in NFS12, Venice.<br/>
		/// </remarks>
		FireInputActionUnion FireInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadInputAction: 'Int32' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 'EntryInputAction' in Glacier, Kingston, PVZGW3, 'EntryInputActionEnum' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: 1131457753 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 15 in NFS12, Venice.<br/>
		/// </remarks>
		ReloadInputActionUnion ReloadInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleFireModeInputAction: 'Int32' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 'EntryInputAction' in Glacier, Kingston, PVZGW3, 'EntryInputActionEnum' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: -1145593149 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 34 in NFS12, Venice.<br/>
		/// </remarks>
		CycleFireModeInputActionUnion CycleFireModeInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerPullWeight: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TriggerPullWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RateOfFire: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 550.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RateOfFireForBurst: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 550.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RateOfFireForBurst
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RateOfFireForSingleFire: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float RateOfFireForSingleFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BurstsPerMinute: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float BurstsPerMinute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientFireRateMultiplier: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, 0.67 in Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ClientFireRateMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFireDelay: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PreFireDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PendingFireWindow: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float PendingFireWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutomaticDelay: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AutomaticDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireLogicType: 'FireLogicType' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: 2 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		FireLogicType FireLogicType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireLogicTypeArray: 'FireLogicType[]' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'Int32[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		FireLogicTypeArrayUnion FireLogicTypeArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadInfoArray: 'ReloadInfo[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IReloadInfo> ReloadInfoArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadLogic: 'ReloadLogic' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ReloadLogic ReloadLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireLogicSwitchOnZoom: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool FireLogicSwitchOnZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadInfoIgnoreAmmoToFillMagCheck: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool ReloadInfoIgnoreAmmoToFillMagCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyReloadStripperClipSize: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool OnlyReloadStripperClipSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldOffReloadUntilFireRelease: 'Boolean' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool HoldOffReloadUntilFireRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldOffReloadUntilZoomRelease: 'Boolean' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool HoldOffReloadUntilZoomRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceReloadActionOnFireTrigger: 'Boolean' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ForceReloadActionOnFireTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysAutoReload: 'Boolean' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AlwaysAutoReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoReloadIgnoreFireTriggerPressed: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AutoReloadIgnoreFireTriggerPressed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClosedBolt: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool ClosedBolt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadDelay: 'Float32' in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ReloadDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadTime: 'Float32' in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 3.6 in Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ReloadTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadTimerArray: 'Float32[]' in Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> ReloadTimerArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadTimeBulletsLeft: 'Float32' in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: -1.0 in Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark, 3.6 in NFS12.<br/>
		/// </remarks>
		float ReloadTimeBulletsLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadThreshold: 'Float32' in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.75 in Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ReloadThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadType: 'ReloadType' in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: 1 in Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ReloadType ReloadType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DualFiringInput: '_type_0x5ca36339' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x5ca36339? DualFiringInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForgivingTriggerPullWeight: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.95 in Glacier, Kingston.<br/>
		/// </remarks>
		float ForgivingTriggerPullWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetPreFireWaitOnRelease: 'Boolean' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: false in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool ResetPreFireWaitOnRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseChargeUpLogic: 'Boolean' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: false in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool UseChargeUpLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeUpIncrease: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ChargeUpIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeUpDecrease: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ChargeUpDecrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetChargeUpOnFireEnd: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool ResetChargeUpOnFireEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6fc68886: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x6fc68886
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x802ac8be: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x802ac8be
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatSingleFireOnTriggerHold: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool RepeatSingleFireOnTriggerHold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BinaryTrigger: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool BinaryTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PendingReloadWindow: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float PendingReloadWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickStripperClipReloadAbort: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool QuickStripperClipReloadAbort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanReloadWhileZooming: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool CanReloadWhileZooming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChamberCapacity: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		uint ChamberCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HyperburstEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool HyperburstEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HyperburstRateOfFire: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1200.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float HyperburstRateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireLogicDataAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt FireLogicDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickSwitchBackDelay: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.25 in Havana.<br/>
		/// </remarks>
		float QuickSwitchBackDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PendingFireIgnoreFireRateWindow: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float PendingFireIgnoreFireRateWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CorrectedAutomaticFireReplication: 'Boolean' in Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool CorrectedAutomaticFireReplication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumFireTime: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinimumFireTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnZoomOnReload: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool UnZoomOnReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosivesReclaimDelay: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float ExplosivesReclaimDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonatorLogic: 'DetonatorLogicType' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		DetonatorLogicType DetonatorLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOpenBoltWeapon: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool IsOpenBoltWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstReloadTimeOverride: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float FirstReloadTimeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutomaticFirePrimingTime: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float AutomaticFirePrimingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimingFireInputAction: 'Int32' in PVZGW1, PVZGW2, 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1018302687 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		PrimingFireInputActionUnion PrimingFireInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PunchComboBehavior: 'PunchComboBehaviorData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPunchComboBehaviorData? PunchComboBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerDetonateRumble: 'RumbleTriggerData' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IRumbleTriggerData TriggerDetonateRumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RateOfFireIncreasePerAutomaticShot: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float RateOfFireIncreasePerAutomaticShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RateOfFireIncreaseMaximum: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float RateOfFireIncreaseMaximum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadTimeMultiplier: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ReloadTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternateFireAndDetonate: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool AlternateFireAndDetonate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargedPunchReleaseRecoveryTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.6 in PVZGW3.<br/>
		/// </remarks>
		float ChargedPunchReleaseRecoveryTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyTrackedProjectilesOnWeaponDestroy: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool DestroyTrackedProjectilesOnWeaponDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackProjectiles: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool TrackProjectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFireDelayCompleteImmediate: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool PreFireDelayCompleteImmediate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantRateOfFire: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool InstantRateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManualFirePriming: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ManualFirePriming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFireDelayHandlesRelease: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool PreFireDelayHandlesRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReloadDelay: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0.0 in Pamplona.<br/>
		/// </remarks>
		float PostReloadDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BridgeDelay: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0.0 in Pamplona.<br/>
		/// </remarks>
		float BridgeDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeInputAction: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: -1341426433 in Walrus.<br/>
		/// </remarks>
		int ChargeInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayBetweenBursts: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: -1.0 in Warsaw.<br/>
		/// </remarks>
		float DelayBetweenBursts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFireDelayZoomed: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: -1.0 in Warsaw.<br/>
		/// </remarks>
		float PreFireDelayZoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFireRequireHold: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 1.0 in Warsaw.<br/>
		/// </remarks>
		float PreFireRequireHold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomTransitionDisableFire: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: false in Warsaw.<br/>
		/// </remarks>
		bool ZoomTransitionDisableFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
