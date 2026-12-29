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
	/// JointTransformProxy, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IJointTransformProxy
	{
		/// <remarks>
		/// T: 'Vec3' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec3 T
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Q: 'Quat' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		IQuat Q
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleRegion: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int ScaleRegion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
