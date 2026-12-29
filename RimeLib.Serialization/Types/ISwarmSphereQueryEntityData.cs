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
	/// SwarmSphereQueryEntityData, declared in FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface ISwarmSphereQueryEntityData :
		ISwarmBaseQueryEntityData
	{
		/// <remarks>
		/// SphereQueryPos: 'Vec3' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC26, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 SphereQueryPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SphereQueryRadius: 'Float32' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 10.0 in FC26, Glacier.<br/>
		/// </remarks>
		float SphereQueryRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
