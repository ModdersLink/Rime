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
	/// WeaponAnimationSettings, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponAnimationSettings :
		IGameDataContainer
	{
		/// <remarks>
		/// Binding: 'WeaponAnimationEntityBinding' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { Fired: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsDrawing: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsChargingCancelled: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AimPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsCharging: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsFiring: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsTargetLockComplete: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsGatheringLockOnTargets: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EjectMag: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsAltFireModeActive: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsChargingFinished: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsHolstering: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond, { IsChargingCancelled: { AssetRef: null }, IsHolstering: { AssetRef: null }, Fired: { AssetRef: null }, IsTargetLockComplete: { AssetRef: null }, IsChargingFinished: { AssetRef: null }, IsGatheringLockOnTargets: { AssetRef: null }, AimPosition: { AssetRef: null }, IsReloading: { AssetRef: null }, IsCharging: { AssetRef: null }, IsDrawing: { AssetRef: null }, IsFiring: { AssetRef: null } } in Morrison.<br/>
		/// </remarks>
		IWeaponAnimationEntityBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetLockCompleteDelay: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.2 in Beyond, Morrison.<br/>
		/// </remarks>
		float TargetLockCompleteDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAimPositionBlendTime: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float TargetAimPositionBlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
