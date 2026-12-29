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
	/// AnimatableAttachData, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
	/// Default of EntityLinkData.LinkName: "AttachToAnimatable" in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IAnimatableAttachData :
		IEntityAttachData,
		IDataContainer
	{
		/// <summary>
		/// The type of AnimatableAttachData.Bone, which differs between games.
		/// </summary>
		/// <remarks>
		/// GameplayBones: 'GameplayBones' from Casablanca, Incom, Walrus.<br/>
		/// IDiceBoneId?: 'DiceBoneId' from Glacier, Kingston.<br/>
		/// </remarks>
		public union BoneUnion(GameplayBones, IDiceBoneId?);

		/// <remarks>
		/// Bone: 'GameplayBones' in Casablanca, Incom, Walrus, 'DiceBoneId' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, none in Glacier, Kingston.<br/>
		/// Default: -1 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		BoneUnion Bone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointNameHash: 'Int32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0 in Tunguska.<br/>
		/// </remarks>
		int JointNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointIndex: 'Int32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: -1 in Tunguska.<br/>
		/// </remarks>
		int JointIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'LinearTransform' in Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Tunguska.<br/>
		/// </remarks>
		new ILinearTransform Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRotation: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		new bool UseRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
