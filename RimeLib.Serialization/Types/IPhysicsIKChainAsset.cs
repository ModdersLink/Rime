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
	/// PhysicsIKChainAsset, declared in FC25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Morrison.<br/>
	/// </remarks>
	public interface IPhysicsIKChainAsset :
		IAntAsset
	{
		/// <remarks>
		/// IKRoot: 'JointMapTemplateIDAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? IKRoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IKEnd: 'JointMapTemplateIDAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? IKEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IKTarget: 'JointMapTemplateIDAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? IKTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearStrength: 'FloatAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IFloatAsset? LinearStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularStrength: 'FloatAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IFloatAsset? AngularStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTranslationEffectorAsset: 'EffectorAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IEffectorAsset? TargetTranslationEffectorAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTranslationGS: 'Vector3Asset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IVector3Asset? TargetTranslationGS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetRotationEffectorAsset: 'EffectorAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IEffectorAsset? TargetRotationEffectorAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetRotationGS: 'QuaternionAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IQuaternionAsset? TargetRotationGS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetRotationJoint: 'JointMapTemplateIDAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? TargetRotationJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsActive: 'AntAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IAntAsset? IsActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceLimit: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 100.0 in FC25, Morrison.<br/>
		/// </remarks>
		float ForceLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TorqueLimit: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 100.0 in FC25, Morrison.<br/>
		/// </remarks>
		float TorqueLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTranslationEffector: 'Int32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: -1 in FC25, Morrison.<br/>
		/// </remarks>
		int TargetTranslationEffector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTranslationType: 'IKTargetAssetType' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1 in FC25, Morrison.<br/>
		/// </remarks>
		IKTargetAssetType TargetTranslationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetRotationEffector: 'Int32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: -1 in FC25, Morrison.<br/>
		/// </remarks>
		int TargetRotationEffector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetRotationType: 'IKTargetAssetType' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0 in FC25, Morrison.<br/>
		/// </remarks>
		IKTargetAssetType TargetRotationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAngularJointConstraints: 'Boolean' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: true in FC25, Morrison.<br/>
		/// </remarks>
		bool EnableAngularJointConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
