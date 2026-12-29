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
	/// RelativeIkEntryData, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface IRelativeIkEntryData
	{
		/// <remarks>
		/// IKJointEffectorID: 'EffectorID' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 44 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		EffectorID IKJointEffectorID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredIKJointEffectorID: 'EffectorID' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 44 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		EffectorID MirroredIKJointEffectorID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IKJointMapTemplateID: 'JointMapTemplateIDAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? IKJointMapTemplateID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredIKJointMapTemplateID: 'JointMapTemplateIDAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? MirroredIKJointMapTemplateID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IKJointTranslationWeight: 'Vec3' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IVec3 IKJointTranslationWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeJointMapTemplateID: 'JointMapTemplateIDAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? RelativeJointMapTemplateID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredRelativeJointMapTemplateID: 'JointMapTemplateIDAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? MirroredRelativeJointMapTemplateID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PullJointTranslationWeight: 'Vec3' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IVec3 PullJointTranslationWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PullJointMapTemplateID: 'JointMapTemplateIDAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? PullJointMapTemplateID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredPullJointMapTemplateID: 'JointMapTemplateIDAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? MirroredPullJointMapTemplateID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAnimatableId: 'AnimatableIdAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAnimatableIdAsset? TargetAnimatableId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInTime: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 10.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float BlendInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOutTime: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 10.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float BlendOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInCurveType: 'RIKBlendCurveType' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		RIKBlendCurveType BlendInCurveType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOutCurveType: 'RIKBlendCurveType' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		RIKBlendCurveType BlendOutCurveType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalReachModifier: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 1.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float GlobalReachModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuantizedRelTranslationList: 'UInt16[]' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IList<ushort> QuantizedRelTranslationList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelTranslationMin: 'Vec3' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IVec3 RelTranslationMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelTranslationRange: 'Vec3' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IVec3 RelTranslationRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelTranslationOffset: 'Int32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		int RelTranslationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RIKWeightVsHeightDiffCurve: 'PiecewiseLinearCurve' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IPiecewiseLinearCurve RIKWeightVsHeightDiffCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuantizedRelRotationList: 'UInt16[]' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IList<ushort> QuantizedRelRotationList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelRotationOffset: 'Int32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		int RelRotationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryOptions: 'UInt8' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		byte EntryOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofTarget: 'RIKDofTarget' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		RIKDofTarget DofTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachModifierGS: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? ReachModifierGS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveCondition: 'RIKActiveCondition' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		RIKActiveCondition ActiveCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstraintType: 'RIKConstraintType' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		RIKConstraintType ConstraintType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationOffset: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? TranslationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualJointTranslationOffset: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? VirtualJointTranslationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTCurve: 'PiecewiseLinearCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPiecewiseLinearCurve ReachTCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachRCurve: 'PiecewiseLinearCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPiecewiseLinearCurve ReachRCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetRelativeOrientation: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool UseTargetRelativeOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetScaleToScaleRelativeTranslation: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool UseTargetScaleToScaleRelativeTranslation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertReachModifier: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool InvertReachModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
