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
	/// IncomSquadronAIVehicleStateTraceData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom.<br/>
	/// </remarks>
	public interface IIncomSquadronAIVehicleStateTraceData
	{
		/// <remarks>
		/// WorldTransform: 'LinearTransform' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom.<br/>
		/// </remarks>
		ILinearTransform WorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom.<br/>
		/// </remarks>
		IVec3 Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
