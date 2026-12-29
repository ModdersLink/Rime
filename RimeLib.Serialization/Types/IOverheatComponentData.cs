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
	/// OverheatComponentData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IOverheatComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// OverheatConfig: 'OverheatConfig' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IOverheatConfig? OverheatConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'Guid' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Walrus.<br/>
		/// </remarks>
		Guid Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CorrectionMask: 'Int32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		int CorrectionMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHeatMultiplier: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float DefaultHeatMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatOverrideConfigIndex: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: -1 in Walrus.<br/>
		/// </remarks>
		int OverheatOverrideConfigIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatMultiplier: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatDropMultiplier: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1.0 in Walrus.<br/>
		/// </remarks>
		float HeatDropMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DifficultyDecreaseOnResetHeat: 'Int32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		int DifficultyDecreaseOnResetHeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatModificationAmount: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float HeatModificationAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatEffect: 'FireEffectData' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false } in Whiteshark.<br/>
		/// </remarks>
		IFireEffectData OverheatEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveCooldownSettings: 'ActiveCooldownSettings' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// Default: { SuccessPenaltyTime: 0.0, FailurePenaltyTime: -1.0, MinimumTriggerHeat: 0.0, MinimumTriggerHeatTime: 0.0, DifficultyInterval: null, DifficultyIncrementation: { OnSuccess: 1, OnFailure: -100, OnNoTrigger: 0 }, OnSuccessExitOverheatDelay: -1.0, OnFailureExitOverheatDelay: -1.0, EnableActiveCooldown: false } in Whiteshark.<br/>
		/// </remarks>
		IActiveCooldownSettings ActiveCooldownSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatPerBullet: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.0 in Whiteshark.<br/>
		/// </remarks>
		float HeatPerBullet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatDropPerSecond: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.2 in Whiteshark.<br/>
		/// </remarks>
		float HeatDropPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatedDropMultiplier: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1.0 in Whiteshark.<br/>
		/// </remarks>
		float OverheatedDropMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatPenaltyTime: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 3.0 in Whiteshark.<br/>
		/// </remarks>
		float OverHeatPenaltyTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatThreshold: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.8 in Whiteshark.<br/>
		/// </remarks>
		float OverHeatThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatDropDelay: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.0 in Whiteshark.<br/>
		/// </remarks>
		float OverheatDropDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitOverheatDelay: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.0 in Whiteshark.<br/>
		/// </remarks>
		float ExitOverheatDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSettings: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool OverrideSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowWeaponToOverrideHeat: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool AllowWeaponToOverrideHeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCooldown: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool EnableCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowOverheating: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool AllowOverheating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
