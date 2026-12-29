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
	/// HavanaBoundingBoxComponentData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IHavanaBoundingBoxComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// MinBounds: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: -1.0, y: -1.0, z: -1.0 } in Havana.<br/>
		/// </remarks>
		IVec3 MinBounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBounds: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Havana.<br/>
		/// </remarks>
		IVec3 MaxBounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
