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
	/// JetEngineConfig, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IJetEngineConfig
	{
		/// <remarks>
		/// Position: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringSensitivity: 'SimpleCurveFixed' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { P1: { X: -666666.0, Y: -666666.0 }, P2: { X: -666666.0, Y: -666666.0 }, P3: { X: -666666.0, Y: -666666.0 }, p4: { X: -666666.0, Y: -666666.0 }, p5: { X: -666666.0, Y: -666666.0 }, p6: { X: -666666.0, Y: -666666.0 }, p7: { X: -666666.0, Y: -666666.0 }, p8: { X: -666666.0, Y: -666666.0 }, p9: { X: -666666.0, Y: -666666.0 }, p10: { X: -666666.0, Y: -666666.0 }, P11: { X: -666666.0, Y: -666666.0 }, p12: { X: -666666.0, Y: -666666.0 }, p13: { X: -666666.0, Y: -666666.0 }, P14: { X: -666666.0, Y: -666666.0 }, P15: { X: -666666.0, Y: -666666.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ISimpleCurveFixed SteeringSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Torque: 'SimpleCurveFixed' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { P1: { X: -666666.0, Y: -666666.0 }, P2: { X: -666666.0, Y: -666666.0 }, P3: { X: -666666.0, Y: -666666.0 }, p4: { X: -666666.0, Y: -666666.0 }, p5: { X: -666666.0, Y: -666666.0 }, p6: { X: -666666.0, Y: -666666.0 }, p7: { X: -666666.0, Y: -666666.0 }, p8: { X: -666666.0, Y: -666666.0 }, p9: { X: -666666.0, Y: -666666.0 }, p10: { X: -666666.0, Y: -666666.0 }, P11: { X: -666666.0, Y: -666666.0 }, p12: { X: -666666.0, Y: -666666.0 }, p13: { X: -666666.0, Y: -666666.0 }, P14: { X: -666666.0, Y: -666666.0 }, P15: { X: -666666.0, Y: -666666.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ISimpleCurveFixed Torque
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleInputPitchMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AngleInputPitchMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectionVectorIndex: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Glacier, Kingston.<br/>
		/// </remarks>
		uint DirectionVectorIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVehicleHeightOffset: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MaxVehicleHeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchForceModifier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float PitchForceModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMagnitudeMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ForceMagnitudeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleInputYMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 90.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AngleInputYMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTurnable: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsTurnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseHullInWaterTest: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool UseHullInWaterTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsWaterJetEngine: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool IsWaterJetEngine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseForcePositionWaterTest: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool UseForcePositionWaterTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
