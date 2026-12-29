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
	/// AwarenessComponentData, declared in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAwarenessComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of AwarenessComponentData.ReferenceJoint, which differs between games.
		/// </summary>
		/// <remarks>
		/// GameplayBones: 'GameplayBones' from Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IDiceBoneId?: 'DiceBoneId' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ReferenceJointUnion(GameplayBones, IDiceBoneId?);

		/// <summary>
		/// The type of AwarenessComponentData.OwnTargetBone, which differs between games.
		/// </summary>
		/// <remarks>
		/// GameplayBones: 'GameplayBones' from Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IDiceBoneId?: 'DiceBoneId' from Glacier, Kingston.<br/>
		/// </remarks>
		public union OwnTargetBoneUnion(GameplayBones, IDiceBoneId?);

		/// <summary>
		/// The type of AwarenessComponentData.DamageInflictorTargetBone, which differs between games.
		/// </summary>
		/// <remarks>
		/// GameplayBones: 'GameplayBones' from Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IDiceBoneId?: 'DiceBoneId' from Glacier, Kingston.<br/>
		/// </remarks>
		public union DamageInflictorTargetBoneUnion(GameplayBones, IDiceBoneId?);

		/// <remarks>
		/// OverrideLookatTargetWorldPos: 'Vec3' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 OverrideLookatTargetWorldPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'AwarenessComponentBinding' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Incom, Kingston, Walrus, none in Glacier, Havana, PVZGW1, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { RelativeLookAtPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeLookAtYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasAwarenessTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NearbyThreat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NearbyThreatDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AmbientThreat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsFriendly: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsInSameSquad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LookAtTargetType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Incom, Tunguska, Walrus, Whiteshark, { Disabled: { AssetRef: null }, RelativeLookAtPitch: { AssetRef: null }, HasAwarenessTarget: { AssetRef: null }, ExplosionDirection: { AssetRef: null }, IsFriendly: { AssetRef: null }, LookAtTargetType: { AssetRef: null }, HasLookAtAngles: { AssetRef: null }, IsInSameSquad: { AssetRef: null }, NearbyThreatDirection: { AssetRef: null }, NearbyThreat: { AssetRef: null }, AwarenessTargetWorldPos: { AssetRef: null }, AmbientThreat: { AssetRef: null }, RelativeLookAtYaw: { AssetRef: null }, ExplosionNearby: { AssetRef: null } } in Glacier, { RelativeLookAtPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeLookAtYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasAwarenessTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NearbyThreat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NearbyThreatDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AmbientThreat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, PVZGW1, Warsaw, { ExplosionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RelativeLookAtPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsInSameSquad: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, NearbyThreat: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RelativeLookAtYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsFriendly: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LookAtTargetType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AmbientThreat: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HasAwarenessTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ExplosionNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, NearbyThreatDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston.<br/>
		/// </remarks>
		IAwarenessComponentBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceJoint: 'GameplayBones' in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'DiceBoneId' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, Kingston.<br/>
		/// Default: 3 in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ReferenceJointUnion ReferenceJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnTargetBone: 'GameplayBones' in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'DiceBoneId' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, Kingston.<br/>
		/// Default: 3 in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		OwnTargetBoneUnion OwnTargetBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnTargetRange: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 5.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float OwnTargetRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageInflictorTargetDuration: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 2.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DamageInflictorTargetDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageInflictorTargetBone: 'GameplayBones' in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'DiceBoneId' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, Kingston.<br/>
		/// Default: 3 in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		DamageInflictorTargetBoneUnion DamageInflictorTargetBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinLookatSoldierDuration: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 2.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MinLookatSoldierDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLookatSoldierDuration: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 6.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxLookatSoldierDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinIgnoreSoldierDuration: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 5.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MinIgnoreSoldierDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxIgnoreSoldierDuration: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 10.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxIgnoreSoldierDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtSlerpSpeed: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 4.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float LookAtSlerpSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleReactRadius: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 4.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float VehicleReactRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSpeedThreshold: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 5.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float VehicleSpeedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleDirectionConeAngle: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 90.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float VehicleDirectionConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleReactionDuration: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 3.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float VehicleReactionDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasOwnTarget: 'Boolean' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool HasOwnTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputRawLookAtAngles: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool OutputRawLookAtAngles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideLookatTarget: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool OverrideLookatTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationSignificanceThreshold: 'Significance' in Glacier.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Glacier.<br/>
		/// Default: 3 in Glacier.<br/>
		/// </remarks>
		Significance AnimationSignificanceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfc83f85d: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xfc83f85d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleUpdateRate: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float VehicleUpdateRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
