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
	/// HeroNarrativeSystemComponentData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IHeroNarrativeSystemComponentData :
		ICharacterNarrativeSystemComponentData
	{
		/// <remarks>
		/// ClampSpeedInputChannel: 'FloatChannelData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IFloatChannelData? ClampSpeedInputChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding1p: 'NarrativeSystemPersonViewBinding' in Walrus.<br/>
		/// Flags: Blittable in Walrus.<br/>
		/// Default: { CharacterPlayingTransitionAnim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatedCameraBlend: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Walrus.<br/>
		/// </remarks>
		INarrativeSystemPersonViewBinding Binding1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding3p: 'NarrativeSystemPersonViewBinding' in Walrus.<br/>
		/// Flags: Blittable in Walrus.<br/>
		/// Default: { CharacterPlayingTransitionAnim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatedCameraBlend: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Walrus.<br/>
		/// </remarks>
		INarrativeSystemPersonViewBinding Binding3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateCombatData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateCombatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateCombatStealthData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateCombatStealthData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateNonCombatRegularData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateNonCombatRegularData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateNonCombatHubData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateNonCombatHubData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateNonCombatGunDownData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateNonCombatGunDownData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateNonCombatUnarmedData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateNonCombatUnarmedData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateNonCombatHoloComData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateNonCombatHoloComData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateCinematicData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateCinematicData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrativeStateCinematicNoCameraData: 'CharacterNarrativeStateData' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { CameraModifier: { Camera3PMode: 0, Camera3PSide: 0, CameraSmallSpaceMode: 0, CameraRollMode: 0, CameraRollFactor_1p: 1.0, CameraRollFactor_3p: 1.0, CameraRollFactor_Other: 0.0, CameraRoll: 0.0 }, MoveSpeedMultiplier: 1.0, UseCameraModifier: false } in Walrus.<br/>
		/// </remarks>
		ICharacterNarrativeStateData NarrativeStateCinematicNoCameraData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateTransitionMinDuration: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.2 in Walrus.<br/>
		/// </remarks>
		float StateTransitionMinDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateTransitionMaxDuration: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 2.0 in Walrus.<br/>
		/// </remarks>
		float StateTransitionMaxDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedMultiplierBlendingSpeed: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1.0 in Walrus.<br/>
		/// </remarks>
		float MoveSpeedMultiplierBlendingSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
