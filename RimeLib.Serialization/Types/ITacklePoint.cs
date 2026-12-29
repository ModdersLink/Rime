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
	/// TacklePoint, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface ITacklePoint
	{
		/// <remarks>
		/// IKCage: 'IKCage' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// Default: { Dimensions: { TolPos: { x: 0.0, y: 0.0, z: 0.0 }, TolNeg: { x: 0.0, y: 0.0, z: 0.0 }, TolPosInv: { x: 0.0, y: 0.0, z: 0.0 }, TolNegInv: { x: 0.0, y: 0.0, z: 0.0 } }, Point: { TransformChain: null } } in FC25, FC26, { Dimensions: { TolPos: { x: 0.0, y: 0.0, z: 0.0 }, TolNeg: { x: 0.0, y: 0.0, z: 0.0 }, TolPosInv: { x: 0.0, y: 0.0, z: 0.0 }, TolNegInv: { x: 0.0, y: 0.0, z: 0.0 } }, Point: { Pairs: null, NumPairs: 0 } } in Morrison.<br/>
		/// </remarks>
		IIKCage IKCage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchPlaneNormal: 'Vec3' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IVec3 TouchPlaneNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FootVelocity: 'Vec3' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IVec3 FootVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchPlaneYaw: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float TouchPlaneYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchPlanePitch: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float TouchPlanePitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
