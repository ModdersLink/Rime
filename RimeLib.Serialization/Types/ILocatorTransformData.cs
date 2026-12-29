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
	/// LocatorTransformData, declared in Beyond, Excalibur, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Morrison, Talladega, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ILocatorTransformData
	{
		/// <remarks>
		/// Translation: 'Vec3' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IVec3 Translation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'Quat' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IQuat Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'Float32' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		float Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
