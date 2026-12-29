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
	/// FootprintSize, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IFootprintSize :
		IFootprintNodeBase
	{
		/// <remarks>
		/// Dimensions: 'Vec3' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 2.0, y: 2.0, z: 2.0 } in Casablanca, { X: 2.0, Y: 2.0, Z: 2.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 Dimensions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionTags: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint SuppressionTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
