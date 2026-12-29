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
	/// EACharacterPhysicsComponentPosition, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface IEACharacterPhysicsComponentPosition
	{
		/// <remarks>
		/// Orientation: 'Quat' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IQuat Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Translation: 'Vec3' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IVec3 Translation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
