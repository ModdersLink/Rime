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
	/// OffsetSpline, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, FC25, FC26, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IOffsetSpline
	{
		/// <remarks>
		/// rotation: 'Vec3' in Beyond, Excalibur, FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26.<br/>
		/// </remarks>
		IVec3 rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// offset: 'Float32' in Beyond, Excalibur, FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in Beyond, Excalibur, FC25, FC26.<br/>
		/// </remarks>
		float offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// reverse: 'Boolean' in Beyond, Excalibur, FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Blittable in FC26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26.<br/>
		/// </remarks>
		bool reverse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reverse: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool Reverse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
