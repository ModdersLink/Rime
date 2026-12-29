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
	/// WaterDisturbParams, declared in Beyond, Contact, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IWaterDisturbParams
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in Beyond, Contact, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, Excalibur, Morrison, PVZGW3, Roboto, Talladega, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Impulse: 'Vec3' in Beyond, Contact, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Contact, Excalibur, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Impulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainHeight: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float TerrainHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
