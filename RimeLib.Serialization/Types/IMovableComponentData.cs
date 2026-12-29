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
	/// MovableComponentData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IMovableComponentData :
		IRaceVehicleComponentData
	{
		/// <remarks>
		/// LocalBoundingBoxMin: 'Vec3' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: -2.5, y: 0.0, z: -2.5 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec3 LocalBoundingBoxMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalBoundingBoxMax: 'Vec3' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 2.5, y: 2.5, z: 2.5 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec3 LocalBoundingBoxMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
