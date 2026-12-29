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
	/// StartingGridTransformData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IStartingGridTransformData
	{
		/// <remarks>
		/// Position: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Orientation: 'Quat' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Excalibur.<br/>
		/// </remarks>
		IQuat Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
