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
	/// SensingSphere, declared in Contact, MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, ValueType in MOHW, Venice.<br/>
	/// </remarks>
	public interface ISensingSphere
	{
		/// <remarks>
		/// Position: 'Vec3' in Contact, MOHW, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, MOHW, Venice.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, Venice.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadiusSqr: 'Float32' in Contact, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, MOHW, Venice.<br/>
		/// Default: 0.0 in Contact, Venice.<br/>
		/// </remarks>
		float RadiusSqr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
