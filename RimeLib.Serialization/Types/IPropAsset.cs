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
	/// PropAsset, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IPropAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Parts: 'PropPart[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IPropPart> Parts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string PropName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GetNetCollisionCylinderData: 'GetNetCollisionCylinderData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		GetNetCollisionCylinderData GetNetCollisionCylinderData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GetNetCollisionBoxData: 'GetNetCollisionBoxData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		GetNetCollisionBoxData GetNetCollisionBoxData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GetNetCollisionCapsuleData: 'GetNetCollisionCapsuleData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		GetNetCollisionCapsuleData GetNetCollisionCapsuleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssemblyDefinitionAsset: 'RawFileDataAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IRawFileDataAsset? AssemblyDefinitionAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledPartCollisionByIndex: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> DisabledPartCollisionByIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropType: 'SimPropType' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: -1 in FC26.<br/>
		/// </remarks>
		SimPropType PropType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionVolumeType: 'PropVolumeType' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		PropVolumeType CollisionVolumeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioCollisionMaterial: 'PropAudioCollisionMaterial' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 29 in FC26.<br/>
		/// </remarks>
		PropAudioCollisionMaterial AudioCollisionMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsBuilderType: 'PropPhysicsBuilderType' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		PropPhysicsBuilderType PhysicsBuilderType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioCollisionNetMaterial: 'PropAudioCollisionMaterial' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 29 in FC26.<br/>
		/// </remarks>
		PropAudioCollisionMaterial AudioCollisionNetMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberNetCollisionVolumes: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1 in FC26.<br/>
		/// </remarks>
		uint NumberNetCollisionVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRebounder: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsRebounder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGarbage: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsGarbage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeSizeFactorUsesRadius: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool RelativeSizeFactorUsesRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHanging: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsHanging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBreakable: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsBreakable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportNearField: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool SupportNearField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAirFriction: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool ApplyAirFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyRollingFriction: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool ApplyRollingFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
