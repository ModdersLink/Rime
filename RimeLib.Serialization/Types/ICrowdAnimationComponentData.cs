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
	/// CrowdAnimationComponentData, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ICrowdAnimationComponentData :
		IBaseSwarmComponentData
	{
		/// <summary>
		/// The type of CrowdAnimationComponentData.AnimationRecordFramerate, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur, Madden25, Morrison, Roboto, Talladega.<br/>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union AnimationRecordFramerateUnion(uint, IPlatformScalableInt);

		/// <remarks>
		/// TranslationOffset: 'Vec3' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, FC25, FC26, Madden25, Morrison, Roboto, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 TranslationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingPoints: 'TargetTrackingPoint[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<ITargetTrackingPoint> TargetTrackingPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingBones: 'TargetTrackingBones[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<ITargetTrackingBones> TargetTrackingBones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimRuntimeTypeGameState: 'AntRef' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable in Excalibur, Talladega, none in FC25, FC26, Glacier, Madden25, Madden26, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Excalibur, Talladega, { AssetRef: null } in FC25, FC26, Glacier, Madden25, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Roboto.<br/>
		/// </remarks>
		IAntRef AnimRuntimeTypeGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateGamestateDef: 'AntRef' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable in Excalibur, Talladega, none in FC25, FC26, Glacier, Madden25, Madden26, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Excalibur, Talladega, { AssetRef: null } in FC25, FC26, Glacier, Madden25, Morrison, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Roboto.<br/>
		/// </remarks>
		IAntRef TemplateGamestateDef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxStaticAnimationCount: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		uint MaxStaticAnimationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingIndexChangedSpeed: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 3.5 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto.<br/>
		/// </remarks>
		float TargetTrackingIndexChangedSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationRecordFramerate: 'UInt32' in Excalibur, Madden25, Morrison, Roboto, Talladega, 'PlatformScalableInt' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Morrison, Roboto, Talladega, Blittable in FC25, FC26, Glacier, Madden26.<br/>
		/// Default: 30 in Excalibur, Madden25, Morrison, Roboto, Talladega, { Default: 30, Ios: 30, Ps5: 30, Nx: 30, Ps4: 30, Xbsx: 30, Linux: 30, Xb1: 30, Android: 30, Osx: 30 } in FC25, { Ios: 30, Default: 30, Xbsx: 30, Osx: 30, Xb1: 30, Ps5: 30, Sprout: 30, Nx: 30, Ps4: 30, Android: 30, Linux: 30 } in FC26, { Xb1: 30, Ios: 30, Ps5: 30, Default: 30, Xbsx: 30, Linux: 30, Sprout: 30, Android: 30, Nx: 30, Ps4: 30, Osx: 30 } in Glacier.<br/>
		/// </remarks>
		AnimationRecordFramerateUnion AnimationRecordFramerate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingPosChangedSpeed: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 10.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto.<br/>
		/// </remarks>
		float TargetTrackingPosChangedSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToDesyncAgentsOnReplay: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float TimeToDesyncAgentsOnReplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationOffset: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float RotationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAnimationOffset: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float MaxAnimationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationRenderRecordFramerate: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 30 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		uint AnimationRenderRecordFramerate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumAnimatablesPerJob: 'Int32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 8 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		int NumAnimatablesPerJob
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPartTypesWithIndividualAnim: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		uint MaxPartTypesWithIndividualAnim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendFrom0ToMaxOffsetTimeFactor: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 3.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float BlendFrom0ToMaxOffsetTimeFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingMaxRotationAngle: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 75.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float TargetTrackingMaxRotationAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTransitionStreamsCount: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint MaxTransitionStreamsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointTranslationScale: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float JointTranslationScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferRunningStreamsPercent: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint PreferRunningStreamsPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendTimeForTransition: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 30.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float BlendTimeForTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingMaxDistance: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 30.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float TargetTrackingMaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPooledAnimationCount: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		uint MaxPooledAnimationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateInParallelWithGameplay: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, false in FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool UpdateInParallelWithGameplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoReturnFromStaticAnims: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool AutoReturnFromStaticAnims
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingInterpolationEnabled: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool TargetTrackingInterpolationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistributeByDefault: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool DistributeByDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingEnabled: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool TargetTrackingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBlendingStreamOnGPU: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool IsBlendingStreamOnGPU
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAllCharactersGameplayDriven: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool IsAllCharactersGameplayDriven
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGPUForOffsetManager: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool UseGPUForOffsetManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchAnimInstantlyIfNoTransitionSlotFree: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool SwitchAnimInstantlyIfNoTransitionSlotFree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyTransformCorrection: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool ApplyTransformCorrection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateTicksPerFrameFactor: 'Float32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		float UpdateTicksPerFrameFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderSideAnimExec: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool RenderSideAnimExec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphWeightChannelName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string MorphWeightChannelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxStaticAnimFrames: 'Int32' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 50 in FC26, Glacier.<br/>
		/// </remarks>
		int MaxStaticAnimFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePoseHook: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: true in FC26.<br/>
		/// </remarks>
		bool EnablePoseHook
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDynamicAnimationLoading: 'Boolean' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC26, Glacier.<br/>
		/// </remarks>
		bool EnableDynamicAnimationLoading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralDeformationPosition: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden25.<br/>
		/// </remarks>
		IVec3 ProceduralDeformationPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralDeformationMove: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden25.<br/>
		/// </remarks>
		IVec3 ProceduralDeformationMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralDeformationSpeed: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float ProceduralDeformationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationRotationOffset: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float AnimationRotationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralDeformationMinDist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float ProceduralDeformationMinDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralDeformationFullDist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float ProceduralDeformationFullDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorePoseScale: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool IgnorePoseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralDeformationEnabled: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool ProceduralDeformationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyGameViewOverrides: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool ApplyGameViewOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTrackingBoneName: 'CString' in Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Roboto, Talladega.<br/>
		/// Default: "" in Roboto, Talladega.<br/>
		/// </remarks>
		string TargetTrackingBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumTicksForAgentHeadToTargetTransition: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 90 in Talladega.<br/>
		/// </remarks>
		uint NumTicksForAgentHeadToTargetTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumTicksForTargetTransition: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 1 in Talladega.<br/>
		/// </remarks>
		uint NumTicksForTargetTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PercentagePerTargetMaxAgentUpdatesPerFrame: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 2000 in Talladega.<br/>
		/// </remarks>
		uint PercentagePerTargetMaxAgentUpdatesPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
