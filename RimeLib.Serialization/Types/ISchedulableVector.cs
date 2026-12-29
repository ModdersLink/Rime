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
	/// SchedulableVector, declared in Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3.<br/>
	/// </remarks>
	public interface ISchedulableVector :
		IAbstractChildSchedulableData
	{
		/// <remarks>
		/// defaultValue: 'Vec3' in Incom, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, PVZGW3.<br/>
		/// </remarks>
		IVec3 defaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
