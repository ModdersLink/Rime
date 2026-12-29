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
	/// AIDynoComponentData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IAIDynoComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// RideHeight: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float RideHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Acceleration: 'AIDynoCurve' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null } in Jupiter.<br/>
		/// </remarks>
		IAIDynoCurve Acceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Deceleration: 'AIDynoCurve' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null } in Jupiter.<br/>
		/// </remarks>
		IAIDynoCurve Deceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitSpeed: 'AIDynoCurveFamily' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { CurveForArc10: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc30: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc50: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc70: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc90: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc135: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc180: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null } } in Jupiter.<br/>
		/// </remarks>
		IAIDynoCurveFamily ExitSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRadius: 'AIDynoCurveFamily' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { CurveForArc10: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc30: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc50: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc70: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc90: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc135: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc180: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null } } in Jupiter.<br/>
		/// </remarks>
		IAIDynoCurveFamily TurnRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnInput: 'AIDynoCurveFamily' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { CurveForArc10: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc30: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc50: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc70: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc90: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc135: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null }, CurveForArc180: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 }, Points: null } } in Jupiter.<br/>
		/// </remarks>
		IAIDynoCurveFamily TurnInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpDistance: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float JumpDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpTakeoffSpeed: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float JumpTakeoffSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
