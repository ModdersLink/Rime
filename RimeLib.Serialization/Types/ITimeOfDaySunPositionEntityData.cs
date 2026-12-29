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
	/// TimeOfDaySunPositionEntityData, declared in FC25, FC26, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface ITimeOfDaySunPositionEntityData :
		IEntityData
	{
		/// <remarks>
		/// SunPlaneNormal: 'Vec3' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 1.0, z: -1.0 } in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		IVec3 SunPlaneNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularThreshold: 'Float32' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		float AngularThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in FC25, FC26, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Pamplona, Tunguska, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Pamplona, Tunguska.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
