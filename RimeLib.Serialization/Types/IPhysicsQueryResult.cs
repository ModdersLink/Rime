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
	/// PhysicsQueryResult, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in Casablanca.<br/>
	/// </remarks>
	public interface IPhysicsQueryResult
	{
		/// <remarks>
		/// HitNormal: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC26, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 HitNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitPoint: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC26, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 HitPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitEntity: 'SpatialEntity' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		SpatialEntity HitEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitEcsEntity: 'EcsEntityHandle' in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Default: { State: 0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IEcsEntityHandle HitEcsEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineCoordinate: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 0.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		float LineCoordinate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitSourcePart: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		uint HitSourcePart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Overlap: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 0.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		float Overlap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitMaterial: 'MaterialDecl' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Default: { Packed: 0 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IMaterialDecl HitMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsResultCount: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		uint PhysicsResultCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe13c9421: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xe13c9421
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xec1ed67a: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xec1ed67a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7d5107bb: 'EcsEntityHandle' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { State: 0 } in Dingo.<br/>
		/// </remarks>
		IEcsEntityHandle _field_0x7d5107bb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x73c95189: 'EcsEntityHandle' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { State: 0 } in Dingo.<br/>
		/// </remarks>
		IEcsEntityHandle _field_0x73c95189
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfb380d9a: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xfb380d9a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x85af5681: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x85af5681
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitShape: 'SchematicsPhysicsShape' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ISchematicsPhysicsShape HitShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitEcsShapeEntity: 'EcsEntityHandle' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { State: 0 } in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IEcsEntityHandle HitEcsShapeEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
