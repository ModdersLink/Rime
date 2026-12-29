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
	/// RayAsset, declared in FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IRayAsset :
		IAntAsset
	{
		/// <remarks>
		/// Scale: 'Vec3' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC26, Madden25, Madden26, Morrison, { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Quaternion: 'Quat' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in FC26, Madden25, Madden26, Morrison, { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } in Glacier.<br/>
		/// </remarks>
		IQuat Quaternion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Translation: 'Vec3' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC26, Madden25, Madden26, Morrison, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 Translation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeKeyValue: 'Int64' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: 0 in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		long RuntimeKeyValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: 5.0 in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartPadding: 'Float32' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: 0.0 in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float StartPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fatness: 'Float32' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: 0.25 in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float Fatness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
