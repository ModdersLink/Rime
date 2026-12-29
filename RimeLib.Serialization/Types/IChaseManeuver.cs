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
	/// ChaseManeuver, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IChaseManeuver
	{
		/// <remarks>
		/// LowSpeedOffset: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 LowSpeedOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighSpeedOffset: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 HighSpeedOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MType: 'ManeuverType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		ManeuverType MType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
