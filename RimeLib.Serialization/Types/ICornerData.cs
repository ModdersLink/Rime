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
	/// CornerData, declared in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, PVZGW3, Blittable | ValueType in Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega.<br/>
	/// </remarks>
	public interface ICornerData
	{
		/// <remarks>
		/// Pos: 'Vec3' in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Dingo, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Pos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CornerType: 'CornerType' in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona.<br/>
		/// </remarks>
		CornerType CornerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Goal: 'Boolean' in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona.<br/>
		/// </remarks>
		bool Goal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
