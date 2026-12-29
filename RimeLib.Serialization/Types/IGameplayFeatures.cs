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
	/// GameplayFeatures, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IGameplayFeatures :
		ISystemSettings
	{
		/// <summary>
		/// The type of GameplayFeatures.AnimationDRUpperLimitSkipCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC25.<br/>
		/// int: 'Int32' from FC26.<br/>
		/// </remarks>
		public union AnimationDRUpperLimitSkipCountUnion(IPlatformScalableInt, int);

		/// <summary>
		/// The type of GameplayFeatures.MaxPPGKBackUpCatchSection, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC25.<br/>
		/// int: 'Int32' from FC26.<br/>
		/// </remarks>
		public union MaxPPGKBackUpCatchSectionUnion(IPlatformScalableInt, int);

		/// <summary>
		/// The type of GameplayFeatures.PTMDefaultTicksBeforeSearch, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableFloat: 'PlatformScalableFloat' from FC25.<br/>
		/// float: 'Float32' from FC26.<br/>
		/// </remarks>
		public union PTMDefaultTicksBeforeSearchUnion(IPlatformScalableFloat, float);

		/// <summary>
		/// The type of GameplayFeatures.DeltaTicks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableFloat: 'PlatformScalableFloat' from FC25.<br/>
		/// float: 'Float32' from FC26.<br/>
		/// </remarks>
		public union DeltaTicksUnion(IPlatformScalableFloat, float);

		/// <summary>
		/// The type of GameplayFeatures.CpuAiObjectivesUpdateMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC25.<br/>
		/// int: 'Int32' from FC26.<br/>
		/// </remarks>
		public union CpuAiObjectivesUpdateModeUnion(IPlatformScalableInt, int);

		/// <summary>
		/// The type of GameplayFeatures.EnablePPAlternateFrameOptimization, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union EnablePPAlternateFrameOptimizationUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.EnableExaggeratedNetPhysics, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union EnableExaggeratedNetPhysicsUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.EnableAnimationDR, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union EnableAnimationDRUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.EnableLowLODAnimation, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union EnableLowLODAnimationUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.DisableSubAnimations, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union DisableSubAnimationsUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.EnablePPCriticalReducedEvaluation, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union EnablePPCriticalReducedEvaluationUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.EnablePlayerAttachmentSceneOps, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union EnablePlayerAttachmentSceneOpsUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.EnableGKML, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union EnableGKMLUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.EnableLowSpecNetPhysics, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union EnableLowSpecNetPhysicsUnion(IPlatformScalableBool, bool);

		/// <summary>
		/// The type of GameplayFeatures.DisableSecondarySLCs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableBool: 'PlatformScalableBool' from FC25.<br/>
		/// bool: 'Boolean' from FC26.<br/>
		/// </remarks>
		public union DisableSecondarySLCsUnion(IPlatformScalableBool, bool);

		/// <remarks>
		/// AnimationDRUpperLimitSkipCount: 'PlatformScalableInt' in FC25, 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: 0, Ios: 0, Ps5: 0, Nx: 0, Ps4: 0, Xbsx: 0, Linux: 0, Xb1: 0, Android: 0, Osx: 0 } in FC25, 0 in FC26.<br/>
		/// </remarks>
		AnimationDRUpperLimitSkipCountUnion AnimationDRUpperLimitSkipCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPPGKBackUpCatchSection: 'PlatformScalableInt' in FC25, 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: 2, Ios: 2, Ps5: 2, Nx: 2, Ps4: 2, Xbsx: 2, Linux: 2, Xb1: 2, Android: 2, Osx: 2 } in FC25, 2 in FC26.<br/>
		/// </remarks>
		MaxPPGKBackUpCatchSectionUnion MaxPPGKBackUpCatchSection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PTMDefaultTicksBeforeSearch: 'PlatformScalableFloat' in FC25, 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: 2.0, Ios: 2.0, Ps5: 2.0, Nx: 2.0, Ps4: 2.0, Xbsx: 2.0, Linux: 2.0, Xb1: 2.0, Android: 2.0, Osx: 2.0 } in FC25, 2.0 in FC26.<br/>
		/// </remarks>
		PTMDefaultTicksBeforeSearchUnion PTMDefaultTicksBeforeSearch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaTicks: 'PlatformScalableFloat' in FC25, 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: 2.0, Ios: 2.0, Ps5: 2.0, Nx: 2.0, Ps4: 2.0, Xbsx: 2.0, Linux: 2.0, Xb1: 2.0, Android: 2.0, Osx: 2.0 } in FC25, 2.0 in FC26.<br/>
		/// </remarks>
		DeltaTicksUnion DeltaTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CpuAiObjectivesUpdateMode: 'PlatformScalableInt' in FC25, 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: 2, Ios: 2, Ps5: 2, Nx: 2, Ps4: 2, Xbsx: 2, Linux: 2, Xb1: 2, Android: 2, Osx: 2 } in FC25, 2 in FC26.<br/>
		/// </remarks>
		CpuAiObjectivesUpdateModeUnion CpuAiObjectivesUpdateMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen: 'Gen' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1 in FC25, 2 in FC26.<br/>
		/// </remarks>
		Gen Gen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePPAlternateFrameOptimization: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		EnablePPAlternateFrameOptimizationUnion EnablePPAlternateFrameOptimization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableExaggeratedNetPhysics: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		EnableExaggeratedNetPhysicsUnion EnableExaggeratedNetPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAnimationDR: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		EnableAnimationDRUnion EnableAnimationDR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLowLODAnimation: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		EnableLowLODAnimationUnion EnableLowLODAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableSubAnimations: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		DisableSubAnimationsUnion DisableSubAnimations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePPCriticalReducedEvaluation: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		EnablePPCriticalReducedEvaluationUnion EnablePPCriticalReducedEvaluation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePlayerAttachmentSceneOps: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true } in FC25, true in FC26.<br/>
		/// </remarks>
		EnablePlayerAttachmentSceneOpsUnion EnablePlayerAttachmentSceneOps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGKML: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		EnableGKMLUnion EnableGKML
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLowSpecNetPhysics: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		EnableLowSpecNetPhysicsUnion EnableLowSpecNetPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableSecondarySLCs: 'PlatformScalableBool' in FC25, 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, false in FC26.<br/>
		/// </remarks>
		DisableSecondarySLCsUnion DisableSecondarySLCs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableWorldPrediction: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableWorldPrediction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableBallSquash: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableBallSquash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableNextGenLocomotion: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableNextGenLocomotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableContinuousStumbles: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableContinuousStumbles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHighResolutionPlayerNetCollisions: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableHighResolutionPlayerNetCollisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableScaledHighResSLC: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableScaledHighResSLC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableZonalMarking: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableZonalMarking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHighResSLCAnimSetup: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableHighResSLCAnimSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableBGM: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableBGM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableExtraRefereeReaction: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableExtraRefereeReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMusculature: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableMusculature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGDA: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableGDA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableNPTMJostle: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableNPTMJostle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAttackPosEnhancement: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableAttackPosEnhancement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLocomotionProceduralLean: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableLocomotionProceduralLean
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFootCompression: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableFootCompression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCubicReplayInterpolation: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableCubicReplayInterpolation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableScorerChaisersInProClub: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableScorerChaisersInProClub
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableExtraPassEvaluations: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableExtraPassEvaluations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableKidsIntro: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableKidsIntro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePPApproachMultithread: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnablePPApproachMultithread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableBigFoulMomonets: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableBigFoulMomonets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRunningShield: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableRunningShield
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSecondaryRagdollPhysics: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableSecondaryRagdollPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHalfTimeHub: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableHalfTimeHub
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCompactBallTrajectoryEvent: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableCompactBallTrajectoryEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableNonCriticalPPForTrapping: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool DisableNonCriticalPPForTrapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableIncreasedSLCSize: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableIncreasedSLCSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAttackerAutoScanning: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableAttackerAutoScanning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePPDribbling: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnablePPDribbling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOffBallMarkingSpecificAccel: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableOffBallMarkingSpecificAccel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableKloppEOGChoreo: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableKloppEOGChoreo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableStationaryPlayersPrevention: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableStationaryPlayersPrevention
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHighPrequencyPerceptionUpdate: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableHighPrequencyPerceptionUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGuardiolaEOGChoreo: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableGuardiolaEOGChoreo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableNonCriticalPPForKicks: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool DisableNonCriticalPPForKicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHighFidelityPhysicsSolve: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableHighFidelityPhysicsSolve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHighResCrowdStreaming: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableHighResCrowdStreaming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableThroughPassHarvesting: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableThroughPassHarvesting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFatigueReaction: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableFatigueReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePPNonCriticalRequestOptimization: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnablePPNonCriticalRequestOptimization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePlayerGestures: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnablePlayerGestures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMultipleAccelCurveBuckets: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableMultipleAccelCurveBuckets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOOPShortCutScene: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableOOPShortCutScene
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseHighDetailWorldPredictor: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool UseHighDetailWorldPredictor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTopologyEnhancement: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableTopologyEnhancement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMIMIC: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableMIMIC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableG5SceneOps: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableG5SceneOps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableWPAvoidance: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableWPAvoidance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableNextGenKickoffIdles: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableNextGenKickoffIdles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHandBallAvoidance: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableHandBallAvoidance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableKickEvaluationInMidAir: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool DisableKickEvaluationInMidAir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OtpUCCPadProcessingPlayerCount: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 11 in FC26.<br/>
		/// </remarks>
		int OtpUCCPadProcessingPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePositioningML: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnablePositioningML
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableContinueTrapEvaluationOnFallbackBlock: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnableContinueTrapEvaluationOnFallbackBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableExperimentalAnimationFeatures: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnableExperimentalAnimationFeatures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LimitOtpUCCPadProcessingPlayerCount: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool LimitOtpUCCPadProcessingPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCutAwayCinematic: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnableCutAwayCinematic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLayeredPABlinks: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnableLayeredPABlinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDelaySecondaryKickToMainPhysicsStart: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnableDelaySecondaryKickToMainPhysicsStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableContestedBoxOut: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnableContestedBoxOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFasterRunSpeeds: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnableFasterRunSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
