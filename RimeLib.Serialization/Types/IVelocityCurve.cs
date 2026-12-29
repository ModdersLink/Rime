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
	/// VelocityCurve, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IVelocityCurve :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// JumpCurve: 'VelocityControlData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { VerticalVelocityCurve: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 }, MomentumCurve: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 }, LateralAirControlCurve: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 }, FrontAirControlCurve: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 }, BackAirControlCurve: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 }, Duration: 1.0 } in Contact.<br/>
		/// </remarks>
		IVelocityControlData JumpCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
