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
	/// FBPhysicsLinearJointData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IFBPhysicsLinearJointData :
		IDataContainer
	{
		/// <remarks>
		/// BodyAIndexInComponent: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2147483647 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		uint BodyAIndexInComponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyBIndexInComponent: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2147483647 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		uint BodyBIndexInComponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionOnBodyB: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26, Madden25, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 PositionOnBodyB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionOnBodyA: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26, Madden25, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 PositionOnBodyA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb54ac696: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 2147483647 in Dingo.<br/>
		/// </remarks>
		uint _field_0xb54ac696
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf52e4c98: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 2147483647 in Dingo.<br/>
		/// </remarks>
		uint _field_0xf52e4c98
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd6f36692: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xd6f36692
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6bb36c61: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x6bb36c61
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadialLimit: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, -1.0368945e-18 in FC26.<br/>
		/// </remarks>
		float RadialLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
