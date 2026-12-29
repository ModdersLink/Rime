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
	/// SplineAxesControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISplineAxesControllerData :
		IModifierControllerData
	{
		/// <remarks>
		/// YawAxis: 'YawSplineAxesControllerAxisData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IYawSplineAxesControllerAxisData? YawAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAxis: 'PitchSplineAxesControllerAxisData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPitchSplineAxesControllerAxisData? PitchAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressedOffset: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 CompressedOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollAxis: 'RollSplineAxesControllerAxisData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IRollSplineAxesControllerAxisData? RollAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
