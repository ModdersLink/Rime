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
	/// NetworkedSpecialDeathParameters, declared in Incom, Kingston, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, PVZGW3, Walrus, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface INetworkedSpecialDeathParameters
	{
		/// <summary>
		/// The type of NetworkedSpecialDeathParameters.Pose, which differs between games.
		/// </summary>
		/// <remarks>
		/// CharacterPoseType: 'CharacterPoseType' from Incom, Walrus.<br/>
		/// int: 'Int32' from PVZGW3.<br/>
		/// </remarks>
		public union PoseUnion(CharacterPoseType, int);

		/// <remarks>
		/// ForwardSpeed: 'Int32' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		int ForwardSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightSpeed: 'Int32' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		int RightSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitDirection: 'CharacterEntityHitDirection' in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Default: 4 in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// </remarks>
		CharacterEntityHitDirection HitDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomValue: 'Float32' in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// </remarks>
		float RandomValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pose: 'CharacterPoseType' in Incom, Walrus, 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		PoseUnion Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitReactionType: 'HitReactionType' in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// </remarks>
		HitReactionType HitReactionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniqueIndex: 'AIDeathReactionAnimationType' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		AIDeathReactionAnimationType UniqueIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathAnimationTriggered: 'Boolean' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool DeathAnimationTriggered
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnGround: 'Boolean' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool OnGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sprinting: 'Boolean' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool Sprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Explosion: 'Boolean' in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool Explosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitReactionWeaponType: 'AntHitReactionWeaponType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 3 in Kingston.<br/>
		/// </remarks>
		AntHitReactionWeaponType HitReactionWeaponType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'MaterialDamageType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		MaterialDamageType DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
