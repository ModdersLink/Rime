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
	/// SignedDistanceFieldBox, declared in Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden25.<br/>
	/// </remarks>
	public interface ISignedDistanceFieldBox
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in Madden25.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Madden25.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HalfLengths: 'Vec3' in Madden25.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden25.<br/>
		/// </remarks>
		IVec3 HalfLengths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
