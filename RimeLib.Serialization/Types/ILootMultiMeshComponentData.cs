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
	/// LootMultiMeshComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILootMultiMeshComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// PhysicsConfigOverride: 'LootItemPhysicsConfig' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, COMOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, Extents: { X: 0.05, Y: 0.1, Z: 0.1 }, _field_0x27edd7c8: { X: 0.0, Y: -1.25, Z: 0.0 }, DynamicFriction: 0.3, DamageByVelocity: 0.0, PhysicsMaterial: { Packed: 0 }, PhysicsShapePreset: -2053158013, PhysicsSpawnThreshold: 20.0, _field_0x8fec6f99: -1565202580, _field_0xdbf4967e: 5.0, StaticFriction: 0.3, LinearDrag: 0.1, MaxDamageByVelocity: 0.0, Mass: -1.0, AngularDrag: 0.1, _field_0xadfddac3: 1.0, Restitution: 0.0, _field_0x17278df6: true, GravityEnabled: true, _field_0xc3728225: false, _field_0x7ac3ecf5: true, OverrideCenterOfMass: false, _field_0x037732cb: false, _field_0x0b3237b3: false } in Glacier.<br/>
		/// </remarks>
		ILootItemPhysicsConfig PhysicsConfigOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundingBox: 'AxisAlignedBox' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Min: { X: 0.0, Y: 0.0, Z: 0.0 }, Max: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		IAxisAlignedBox BoundingBox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshOptions: 'MeshBaseAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMeshBaseAsset?> MeshOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveMeshIndex: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int ActiveMeshIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransparentFace: 'LootMultiMeshFace' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		LootMultiMeshFace TransparentFace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9af81a4f: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x9af81a4f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePhysics: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool EnablePhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVisible: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool IsVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb0f9d2fb: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xb0f9d2fb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePhysicsConfigOverride: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UsePhysicsConfigOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
