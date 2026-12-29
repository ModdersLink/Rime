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
	/// RiggingOffsetJointOffsetJointData, declared in Beyond, Excalibur, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Talladega, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IRiggingOffsetJointOffsetJointData
	{
		/// <remarks>
		/// InverseBindPose: 'LinearTransform' in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		ILinearTransform InverseBindPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Local: 'Vec3' in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		IVec3 Local
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'UInt32' in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		uint Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
