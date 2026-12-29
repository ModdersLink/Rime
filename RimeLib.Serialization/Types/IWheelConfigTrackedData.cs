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
	/// WheelConfigTrackedData, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IWheelConfigTrackedData :
		IWheelConfigData
	{
		/// <remarks>
		/// ExtraCollisionTests: 'ExtraCollisionTests' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { StartOffset: { x: 0.0, y: 0.0, z: 0.0 }, CollisionTestOffset: { x: 0.0, y: 0.0, z: 0.0 }, ExtraCollisionTestsCount: 0 } in Casablanca, Tunguska, { CollisionTestOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, StartOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, ExtraCollisionTestsCount: 0 } in Kingston.<br/>
		/// </remarks>
		IExtraCollisionTests ExtraCollisionTests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
