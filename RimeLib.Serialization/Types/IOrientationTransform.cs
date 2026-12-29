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
	/// OrientationTransform, declared in Beyond, Contact, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IOrientationTransform :
		IDataContainer
	{
		/// <remarks>
		/// Yaw: 'Float32' in Beyond, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison, Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Beyond, Morrison, Talladega.<br/>
		/// </remarks>
		float Yaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'Float32' in Beyond, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison, Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Beyond, Morrison, Talladega.<br/>
		/// </remarks>
		float Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InternalTransform: 'LinearTransform' in Beyond, Contact, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Morrison, Talladega.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, Morrison, Talladega.<br/>
		/// </remarks>
		ILinearTransform InternalTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roll: 'Float32' in Beyond, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison, Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Beyond, Morrison, Talladega.<br/>
		/// </remarks>
		float Roll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
