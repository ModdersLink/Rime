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
	/// WarpClothDynamicState, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IWarpClothDynamicState
	{
		/// <summary>
		/// The type of WarpClothDynamicState.ColliderMeshHandles, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IWarpClothColliderMeshHandles&gt;: 'WarpClothColliderMeshHandles[]' from Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// IList&lt;IMeshHandle&gt;: 'MeshHandle[]' from FC25, Glacier, Madden26.<br/>
		/// </remarks>
		public union ColliderMeshHandlesUnion(IList<IWarpClothColliderMeshHandles>, IList<IMeshHandle>);

		/// <summary>
		/// The type of WarpClothDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// byte: 'UInt8' from FC25, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(uint, byte);

		/// <remarks>
		/// Gravity: 'Vec3' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo, FC26, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec3 Gravity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalColliders: 'WarpClothColliderSetDefinition' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { CapsuleColliders: null, TaperedCapsuleColliders: null, SphereColliders: null, BoxColliders: null, PlaneColliders: null } in Dingo, { BoxColliders: null, TaperedCapsuleColliders: null, SphereColliders: null, CapsuleColliders: null, PlaneColliders: null } in Dingo_1.0.32.5, { PlaneColliders: null, BoxColliders: null, SphereColliders: null, CapsuleColliders: null, TaperedCapsuleColliders: null } in FC26.<br/>
		/// </remarks>
		IWarpClothColliderSetDefinition ExternalColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterInteractionColliders: 'WarpClothCharacterInteractionColliderSetDefinition' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { Colliders: { CapsuleColliders: null, TaperedCapsuleColliders: null, SphereColliders: null, BoxColliders: null, PlaneColliders: null }, ModelHandle: null } in Dingo, { Colliders: { BoxColliders: null, TaperedCapsuleColliders: null, SphereColliders: null, CapsuleColliders: null, PlaneColliders: null }, ModelHandle: null } in Dingo_1.0.32.5, { Colliders: { PlaneColliders: null, BoxColliders: null, SphereColliders: null, CapsuleColliders: null, TaperedCapsuleColliders: null }, ModelHandle: null } in FC26.<br/>
		/// </remarks>
		IWarpClothCharacterInteractionColliderSetDefinition CharacterInteractionColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderWarpClothHandles: 'WarpClothHandle[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IWarpClothHandle> ColliderWarpClothHandles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderMeshHandles: 'WarpClothColliderMeshHandles[]' in Dingo, Dingo_1.0.32.5, FC26, 'MeshHandle[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ColliderMeshHandlesUnion ColliderMeshHandles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xda264363: '_type_0xb1d2e9c1[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0xb1d2e9c1> _field_0xda264363
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x63ff1e7d: '_type_0x76a271ef[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0x76a271ef> _field_0x63ff1e7d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdhesionForce: 'Float32' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float AdhesionForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfc4fa096: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xfc4fa096
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc55a32e: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xdc55a32e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothArealDensity: 'Float32' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float ClothArealDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyFriction: 'Float32' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float BodyFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd37b0433: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xd37b0433
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf513a8db: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xf513a8db
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd4f16bd1: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xd4f16bd1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x907fee73: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x907fee73
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in Dingo, Dingo_1.0.32.5, FC26, 'UInt8' in FC25, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionLayer: 'UInt8' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		byte CollisionLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x47ca32b5: 'UInt8' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		byte _field_0x47ca32b5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x78287460: 'UInt8' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		byte _field_0x78287460
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf28f0b64: 'UInt8' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		byte _field_0xf28f0b64
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderMeshModelHandle: 'ModelHandle' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IModelHandle ColliderMeshModelHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe8e040a5: '_type_0x23457b5a[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0x23457b5a> _field_0xe8e040a5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6363350d: '_type_0x23bc60ba[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0x23bc60ba> _field_0x6363350d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AerodynamicEffectScale: 'Float32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float AerodynamicEffectScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorScale: 'Float32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float AnchorScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PenetrationScale: 'Float32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float PenetrationScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MediumDensity: 'Float32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float MediumDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalWindScale: 'Float32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float ExternalWindScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LiftToDragRatio: 'Float32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float LiftToDragRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerRetargeting: 'UInt8' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		byte TriggerRetargeting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerReInitialize: 'UInt8' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		byte TriggerReInitialize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerTeleport: 'UInt8' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		byte TriggerTeleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderMeshDeformerHandles: 'MeshDeformerHandle[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IMeshDeformerHandle> ColliderMeshDeformerHandles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerReinitialize: 'UInt8' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden26.<br/>
		/// </remarks>
		byte TriggerReinitialize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderMeshDeformerHandle: 'MeshDeformerHandle' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IMeshDeformerHandle ColliderMeshDeformerHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderMeshHandle: 'MeshHandle' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IMeshHandle ColliderMeshHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
