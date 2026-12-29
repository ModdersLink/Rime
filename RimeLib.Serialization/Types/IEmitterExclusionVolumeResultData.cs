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
	/// EmitterExclusionVolumeResultData, declared in Contact, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, Blittable | Homogeneous | ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface IEmitterExclusionVolumeResultData
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, Incom, Walrus.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HalfExtent: 'Vec3' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IVec3 HalfExtent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
