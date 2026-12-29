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
	/// DangerZoneBoxData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IDangerZoneBoxData :
		IDangerZoneShapeData
	{
		/// <remarks>
		/// Dimensions: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Contact.<br/>
		/// </remarks>
		IVec3 Dimensions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
