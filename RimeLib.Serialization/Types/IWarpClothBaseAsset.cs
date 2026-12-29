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
	/// WarpClothBaseAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IWarpClothBaseAsset :
		IAsset
	{
		/// <summary>
		/// The type of WarpClothBaseAsset.ExternalCollisionLayers, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x7271eaaf: '_type_0x7271eaaf' from Dingo.<br/>
		/// I_type_0x61fa84cf: '_type_0x61fa84cf' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ExternalCollisionLayersUnion(I_type_0x7271eaaf, I_type_0x61fa84cf);

		/// <summary>
		/// The type of WarpClothBaseAsset.GenCapsulesAuxiliaryCollisionMask, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0xf9f966ff: '_type_0xf9f966ff' from Dingo_1.0.32.5.<br/>
		/// ulong: 'UInt64' from FC26.<br/>
		/// </remarks>
		public union GenCapsulesAuxiliaryCollisionMaskUnion(I_type_0xf9f966ff, ulong);

		/// <summary>
		/// The type of WarpClothBaseAsset.GenCapsulesPrimitiveCollisionMask, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0xf9f966ff: '_type_0xf9f966ff' from Dingo_1.0.32.5.<br/>
		/// ulong: 'UInt64' from FC26.<br/>
		/// </remarks>
		public union GenCapsulesPrimitiveCollisionMaskUnion(I_type_0xf9f966ff, ulong);

		/// <remarks>
		/// _field_0x7455ae2d: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x7455ae2d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe0b4429f: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xe0b4429f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gravity: 'Vec3' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { x: 0.0, y: -9.81, z: 0.0 } in Dingo, FC25, FC26, { X: 0.0, Y: -9.81, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 Gravity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeColliders: 'WarpClothColliderSetDefinition' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { CapsuleColliders: null, TaperedCapsuleColliders: null, SphereColliders: null, BoxColliders: null, PlaneColliders: null } in Dingo, { BoxColliders: null, TaperedCapsuleColliders: null, SphereColliders: null, CapsuleColliders: null, PlaneColliders: null } in Dingo_1.0.32.5, { PlaneColliders: null, BoxColliders: null, SphereColliders: null, CapsuleColliders: null, TaperedCapsuleColliders: null } in FC26.<br/>
		/// </remarks>
		IWarpClothColliderSetDefinition RuntimeColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb0a38f8e: '_type_0xe705df04' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0, y: 0 } in Dingo.<br/>
		/// </remarks>
		I_type_0xe705df04 _field_0xb0a38f8e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3643e3bd: '_type_0xe705df04' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0, y: 0 } in Dingo.<br/>
		/// </remarks>
		I_type_0xe705df04 _field_0x3643e3bd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimLodGroup: 'WarpClothSimLodGroup' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IWarpClothSimLodGroup? SimLodGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Anchoring: 'WarpClothAnchoring' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IWarpClothAnchoring? Anchoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionSetupAsset: 'WarpClothCollisionSetupAsset' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IWarpClothCollisionSetupAsset? CollisionSetupAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshCollisionRegionsMaps: 'MeshCollisionRegionsMap[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IMeshCollisionRegionsMap> MeshCollisionRegionsMaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplaceCollisionMeshWithPaddingList: 'ReplaceCollisionMeshWithPadding[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IReplaceCollisionMeshWithPadding> ReplaceCollisionMeshWithPaddingList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpClothResource: 'ResourceRef' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25, Madden25.<br/>
		/// </remarks>
		ResourceRef WarpClothResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalCollisionLayers: '_type_0x7271eaaf' in Dingo, '_type_0x61fa84cf' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { ExternalCollisionLayerHashes: null } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ExternalCollisionLayersUnion ExternalCollisionLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Aerodynamics: 'WarpClothAerodynamics' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IWarpClothAerodynamics? Aerodynamics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvbdMaterialParameters: 'WarpClothAvbdMaterialParameters' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0xd4f16bd1: 0.0, _field_0xd258e968: 1.0, _field_0xb5dd5db5: 1.0, _field_0x0e050c81: 10.0, Mass: 0.01, _field_0x7db9b1de: 1.0, _field_0xd862d1d0: 50.0, _field_0x907fee73: 0.0, _field_0x993a2e1e: 1.0, _field_0x9aa22155: 50.0, _field_0xdeb8d94a: 100.0, _field_0x2016235e: 0.0, ClothArealDensity: 0.0 } in Dingo, { _field_0x6c17fbf5: 1.0, _field_0x1ca4467a: 50.0, _field_0x41c880d4: 1.0, Mass: 0.01, _field_0x50809727: 10.0, LiftToDragRatio: 0.0, _field_0xb6e85888: 1.0, _field_0x47430ec5: 0.0, _field_0xe7bffaaf: 50.0, _field_0x64b0bb21: 100.0, ClothArealDensity: 0.0, _field_0xc063b125: 1.0, MediumDensity: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IWarpClothAvbdMaterialParameters AvbdMaterialParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x20c857eb: '_type_0xa5901439' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x9b00de59: 1.0, _field_0x55115cda: 1.0, _field_0x4c6b9ebc: 1.0, _field_0xb626161b: 1.0, _field_0x2c689192: 1.0, _field_0x0151d8b1: 1.0, _field_0xd6ac10fd: 1.0, _field_0xc15d54ff: 1.0, _field_0x4af7ba6e: 1.0, _field_0x7d21b95d: 1.0, _field_0xff312f40: 0.0 } in Dingo.<br/>
		/// </remarks>
		I_type_0xa5901439 _field_0x20c857eb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4b8ffc61: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.005 in Dingo.<br/>
		/// </remarks>
		float _field_0x4b8ffc61
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x16893841: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 10 in Dingo.<br/>
		/// </remarks>
		uint _field_0x16893841
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc046d7b1: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.15 in Dingo.<br/>
		/// </remarks>
		float _field_0xc046d7b1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xeac8554e: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 8 in Dingo.<br/>
		/// </remarks>
		uint _field_0xeac8554e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x81346dde: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 3.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x81346dde
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6919a74b: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 2 in Dingo.<br/>
		/// </remarks>
		uint _field_0x6919a74b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb9e72319: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 4 in Dingo.<br/>
		/// </remarks>
		uint _field_0xb9e72319
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd1e37dc9: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.005 in Dingo.<br/>
		/// </remarks>
		float _field_0xd1e37dc9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionLayer: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		uint CollisionLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreMeshCollisionColliderRadiusFactor: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.95 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		float PreMeshCollisionColliderRadiusFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x438e86c7: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.025 in Dingo.<br/>
		/// </remarks>
		float _field_0x438e86c7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa8c0061e: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.3 in Dingo.<br/>
		/// </remarks>
		float _field_0xa8c0061e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderFrictionFactor: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.5 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		float ColliderFrictionFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindTags: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 4294967295 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		uint WindTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdhesionForce: 'Float32' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0.5 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float AdhesionForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb36adc41: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1 in Dingo.<br/>
		/// </remarks>
		uint _field_0xb36adc41
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5f941a94: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x5f941a94
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x85ad6ce5: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x85ad6ce5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5c5d5494: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x5c5d5494
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8ffd1b6e: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x8ffd1b6e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7e1916bc: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x7e1916bc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb6bec84a: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xb6bec84a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x48a2a9ea: 'Vec3' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec3 _field_0x48a2a9ea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x229dd061: 'Vec3' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec3 _field_0x229dd061
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenCapsulesAuxiliaryCollisionMask: '_type_0xf9f966ff' in Dingo_1.0.32.5, 'UInt64' in FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: { X: 0, Y: 0 } in Dingo_1.0.32.5, 0 in FC26.<br/>
		/// </remarks>
		GenCapsulesAuxiliaryCollisionMaskUnion GenCapsulesAuxiliaryCollisionMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenCapsulesPrimitiveCollisionMask: '_type_0xf9f966ff' in Dingo_1.0.32.5, 'UInt64' in FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: { X: 0, Y: 0 } in Dingo_1.0.32.5, 0 in FC26.<br/>
		/// </remarks>
		GenCapsulesPrimitiveCollisionMaskUnion GenCapsulesPrimitiveCollisionMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xda75f62a: '_type_0xdadf46b5' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { _field_0x9af9853e: 1.0, _field_0x1c5ffbd3: 1.0, _field_0xeb4e67f6: 1.0, _field_0x3fd0749f: 1.0, _field_0x1b817ac4: 1.0, _field_0xdaa0e940: 1.0, _field_0x5e3eb495: 1.0, _field_0x63f363e8: 1.0, _field_0x8087f6e6: 0.0, _field_0xd15e9416: 1.0, _field_0xd80e818e: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0xdadf46b5 _field_0xda75f62a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefinementLevel: 'UInt32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1 in Dingo_1.0.32.5, FC25, FC26, Glacier, 0 in Madden25.<br/>
		/// </remarks>
		uint RefinementLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FineSolverIterationsCount: 'UInt32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 2 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		uint FineSolverIterationsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorPlaneConstraintMeshCollisionModifier: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.025 in Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		float AnchorPlaneConstraintMeshCollisionModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdhesionDistance: 'Float32' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0.005 in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		float AdhesionDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartitionSize: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.15 in Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		float PartitionSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UncoupledCoarseSolverIterationsCount: 'UInt32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 10 in Dingo_1.0.32.5, FC25, FC26, Glacier, 4 in Madden25.<br/>
		/// </remarks>
		uint UncoupledCoarseSolverIterationsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe4827e9e: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0.3 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float _field_0xe4827e9e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoarseSolverIterationsCount: 'UInt32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 8 in Dingo_1.0.32.5, FC25, FC26, Glacier, 2 in Madden25.<br/>
		/// </remarks>
		uint CoarseSolverIterationsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshCollisionPadding: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.005 in Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		float MeshCollisionPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5d140958: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 3.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float _field_0x5d140958
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvbdIterationsCount: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 4 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint AvbdIterationsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb6d34bfb: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xb6d34bfb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMeshCollisionInCoarseSolver: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: true in Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		bool UseMeshCollisionInCoarseSolver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAdhesion: 'Boolean' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26.<br/>
		/// Default: false in Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		bool EnableAdhesion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSkinned: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		bool IsSkinned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAvbd: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool EnableAvbd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVariableRefinement: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		bool UseVariableRefinement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsulesPrimitiveCollisionMask: 'UInt64' in FC25, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in FC25, Glacier.<br/>
		/// </remarks>
		ulong CapsulesPrimitiveCollisionMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpheresAuxiliaryCollisionMask: 'UInt64' in FC25, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in FC25, Glacier.<br/>
		/// </remarks>
		ulong SpheresAuxiliaryCollisionMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsulesAuxiliaryCollisionMask: 'UInt64' in FC25, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in FC25, Glacier.<br/>
		/// </remarks>
		ulong CapsulesAuxiliaryCollisionMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCapsulesClusteringMask: 'UInt32[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden26.<br/>
		/// </remarks>
		IList<uint> DefaultCapsulesClusteringMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSpheresClusteringMask: 'UInt32[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden26.<br/>
		/// </remarks>
		IList<uint> DefaultSpheresClusteringMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshCollisionClustering: 'MeshCollisionClusteringData[]' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IMeshCollisionClusteringData> MeshCollisionClustering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpheresPrimitiveCollisionMask: 'UInt64' in FC25, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in FC25, Glacier.<br/>
		/// </remarks>
		ulong SpheresPrimitiveCollisionMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuthoringData: 'CString' in FC25, Glacier, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in Glacier, Madden26.<br/>
		/// Default: "" in FC25, Glacier.<br/>
		/// </remarks>
		string AuthoringData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshCollisionClusteringColliderRadiusFactor: 'Float32' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.4 in FC25, FC26, Glacier.<br/>
		/// </remarks>
		float MeshCollisionClusteringColliderRadiusFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultGenCapsulesClusteringMask: 'UInt32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<uint> DefaultGenCapsulesClusteringMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
