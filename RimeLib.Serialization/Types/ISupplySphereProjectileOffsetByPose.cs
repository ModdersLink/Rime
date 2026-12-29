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
	/// SupplySphereProjectileOffsetByPose, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISupplySphereProjectileOffsetByPose
	{
		/// <summary>
		/// The type of SupplySphereProjectileOffsetByPose.Pose, which differs between games.
		/// </summary>
		/// <remarks>
		/// CharacterPoseType: 'CharacterPoseType' from Casablanca.<br/>
		/// FBCharacterPoseType: 'FBCharacterPoseType' from Glacier, Kingston.<br/>
		/// </remarks>
		public union PoseUnion(CharacterPoseType, FBCharacterPoseType);

		/// <remarks>
		/// Offset: 'Vec3' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pose: 'CharacterPoseType' in Casablanca, 'FBCharacterPoseType' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, 2020994791 in Glacier, Kingston.<br/>
		/// </remarks>
		PoseUnion Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
