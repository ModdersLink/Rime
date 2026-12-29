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
	/// DribbleControllerInitParams, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IDribbleControllerInitParams :
		ILocomotionInitParams
	{
		/// <remarks>
		/// IKDelta: 'Vec3' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec3 IKDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchAsset: 'ActorControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IActorControllerAsset? TouchAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMaskAsset: 'BlendMaskListAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBlendMaskListAsset? BlendMaskAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mirror: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Mirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToContact: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float TimeToContact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToEnd: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float TimeToEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YPosError: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float YPosError
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSpeed: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float TargetSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetDirection: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float TargetDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentPhase: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float CurrentPhase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimStartPhaseNoMirror: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float AnimStartPhaseNoMirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimEndPhaseNoMirror: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float AnimEndPhaseNoMirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchPhaseNoMirror: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float TouchPhaseNoMirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInTime: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float BlendInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOutTime: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float BlendOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeoffTime: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float TakeoffTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingTime: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float LandingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaybackRateForNoPhaseMatchOneOff: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1.0 in FC25, FC26.<br/>
		/// </remarks>
		float PlaybackRateForNoPhaseMatchOneOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWeightBlendCurve: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int UseWeightBlendCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IkRigToHikRigDisableSettings: 'DisableIkRigToHikRigSettings' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		DisableIkRigToHikRigSettings IkRigToHikRigDisableSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OneOff: 'Int8' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		sbyte OneOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceLaunch: 'Int8' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		sbyte ForceLaunch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseKESBlend: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool UseKESBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
