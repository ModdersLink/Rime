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
	/// DroidAvoidanceTest, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Walrus, Blittable | ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface IDroidAvoidanceTest
	{
		/// <remarks>
		/// TestOffset: 'Vec3' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 TestOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestLength: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float TestLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
