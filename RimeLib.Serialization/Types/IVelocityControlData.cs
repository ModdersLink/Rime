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
	/// VelocityControlData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact.<br/>
	/// </remarks>
	public interface IVelocityControlData
	{
		/// <remarks>
		/// VerticalVelocityCurve: 'EnvelopeData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 } in Contact.<br/>
		/// </remarks>
		IEnvelopeData VerticalVelocityCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MomentumCurve: 'EnvelopeData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 } in Contact.<br/>
		/// </remarks>
		IEnvelopeData MomentumCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LateralAirControlCurve: 'EnvelopeData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 } in Contact.<br/>
		/// </remarks>
		IEnvelopeData LateralAirControlCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontAirControlCurve: 'EnvelopeData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 } in Contact.<br/>
		/// </remarks>
		IEnvelopeData FrontAirControlCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackAirControlCurve: 'EnvelopeData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Curve: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Multiplier: 1.0 } in Contact.<br/>
		/// </remarks>
		IEnvelopeData BackAirControlCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
