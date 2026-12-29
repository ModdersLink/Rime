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
	/// SoldierPaddedOcclusionComponentData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISoldierPaddedOcclusionComponentData :
		IOcclusionBaseComponentData
	{
		/// <remarks>
		/// Scale: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinThreshold: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 75.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MinThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
