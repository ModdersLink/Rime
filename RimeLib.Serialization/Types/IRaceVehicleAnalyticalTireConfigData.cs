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
	/// RaceVehicleAnalyticalTireConfigData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleAnalyticalTireConfigData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DynamicLoadGradientModifierCurve: 'FloatCurve' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFloatCurve? DynamicLoadGradientModifierCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicLoadLatCurve: 'FloatCurve' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFloatCurve? DynamicLoadLatCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicLoadLongCurve: 'FloatCurve' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFloatCurve? DynamicLoadLongCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakingLongGripforLargeSlipAngles: 'LongGripCurve' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { FinalGrip: 1.5, SpinRatioForPeakGrip: 0.05, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0 } in Excalibur, { SpinRatioForPeakGrip: 0.05, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0, FinalGrip: 1.5 } in Genesis, Jupiter, { FinalGrip: 1.5, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0, SpinRatioForPeakGrip: 0.05 } in Roboto.<br/>
		/// </remarks>
		ILongGripCurve BrakingLongGripforLargeSlipAngles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakingLongGripforZeroSlipAngle: 'LongGripCurve' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { FinalGrip: 1.5, SpinRatioForPeakGrip: 0.05, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0 } in Excalibur, { SpinRatioForPeakGrip: 0.05, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0, FinalGrip: 1.5 } in Genesis, Jupiter, { FinalGrip: 1.5, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0, SpinRatioForPeakGrip: 0.05 } in Roboto.<br/>
		/// </remarks>
		ILongGripCurve BrakingLongGripforZeroSlipAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TractionSlipAngleInfluenceOnLongGrips: 'SlipAngleInfluenceOnLongGrips' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { LateralInfluencePower: 1.0, MinimumSlipAngle: 5.0, LargeSlipAngle: 20.0, MaximumLateralInfluence: 1.0 } in Excalibur, { MinimumSlipAngle: 5.0, LargeSlipAngle: 20.0, MaximumLateralInfluence: 1.0, LateralInfluencePower: 1.0 } in Genesis, Jupiter, { LateralInfluencePower: 1.0, LargeSlipAngle: 20.0, MaximumLateralInfluence: 1.0, MinimumSlipAngle: 5.0 } in Roboto.<br/>
		/// </remarks>
		ISlipAngleInfluenceOnLongGrips TractionSlipAngleInfluenceOnLongGrips
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongGripforLargeSlipAngles: 'LongGripCurve' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { FinalGrip: 1.5, SpinRatioForPeakGrip: 0.05, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0 } in Excalibur, { SpinRatioForPeakGrip: 0.05, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0, FinalGrip: 1.5 } in Genesis, Jupiter, { FinalGrip: 1.5, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0, SpinRatioForPeakGrip: 0.05 } in Roboto.<br/>
		/// </remarks>
		ILongGripCurve LongGripforLargeSlipAngles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TractionSpinRatioInfluenceOnLateralGrips: 'SpinRatioInfluenceOnLateralGrips' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { LongInfluencePower: 0.89, MinimumSpinRatio: 0.0, LargeSpinRatio: 0.6, MaximumLongInfluence: 1.0 } in Excalibur, { MinimumSpinRatio: 0.0, LargeSpinRatio: 0.6, CopLargeSpinRatio: 0.8, MaximumLongInfluence: 1.0, LongInfluencePower: 0.89 } in Genesis, Jupiter, { CopLargeSpinRatio: 0.8, LongInfluencePower: 0.89, LargeSpinRatio: 0.6, MaximumLongInfluence: 1.0, MinimumSpinRatio: 0.0 } in Roboto.<br/>
		/// </remarks>
		ISpinRatioInfluenceOnLateralGrips TractionSpinRatioInfluenceOnLateralGrips
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongGripforZeroSlipAngle: 'LongGripCurve' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { FinalGrip: 1.5, SpinRatioForPeakGrip: 0.05, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0 } in Excalibur, { SpinRatioForPeakGrip: 0.05, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0, FinalGrip: 1.5 } in Genesis, Jupiter, { FinalGrip: 1.5, PeakGrip: 2.5, SpinRatioForFinalGrip: 2.0, SpinRatioForPeakGrip: 0.05 } in Roboto.<br/>
		/// </remarks>
		ILongGripCurve LongGripforZeroSlipAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakingSpinRatioInfluenceOnLateralGrips: 'SpinRatioInfluenceOnLateralGrips' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { LongInfluencePower: 0.89, MinimumSpinRatio: 0.0, LargeSpinRatio: 0.6, MaximumLongInfluence: 1.0 } in Excalibur, { MinimumSpinRatio: 0.0, LargeSpinRatio: 0.6, CopLargeSpinRatio: 0.8, MaximumLongInfluence: 1.0, LongInfluencePower: 0.89 } in Genesis, Jupiter, { CopLargeSpinRatio: 0.8, LongInfluencePower: 0.89, LargeSpinRatio: 0.6, MaximumLongInfluence: 1.0, MinimumSpinRatio: 0.0 } in Roboto.<br/>
		/// </remarks>
		ISpinRatioInfluenceOnLateralGrips BrakingSpinRatioInfluenceOnLateralGrips
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakingSlipAngleInfluenceOnLongGrips: 'SlipAngleInfluenceOnLongGrips' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { LateralInfluencePower: 1.0, MinimumSlipAngle: 5.0, LargeSlipAngle: 20.0, MaximumLateralInfluence: 1.0 } in Excalibur, { MinimumSlipAngle: 5.0, LargeSlipAngle: 20.0, MaximumLateralInfluence: 1.0, LateralInfluencePower: 1.0 } in Genesis, Jupiter, { LateralInfluencePower: 1.0, LargeSlipAngle: 20.0, MaximumLateralInfluence: 1.0, MinimumSlipAngle: 5.0 } in Roboto.<br/>
		/// </remarks>
		ISlipAngleInfluenceOnLongGrips BrakingSlipAngleInfluenceOnLongGrips
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LateralGripforZeroSpinRatio: 'LateralGripCurve' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PeakGrip: 5.0, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0 } in Excalibur, { SlipForPeakGrip: 0.5, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0, PeakGrip: 5.0 } in Genesis, Jupiter, { PeakGrip: 5.0, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0, SlipForPeakGrip: 0.5 } in Roboto.<br/>
		/// </remarks>
		ILateralGripCurve LateralGripforZeroSpinRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LateralGripforLargeSpinRatio: 'LateralGripCurve' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PeakGrip: 5.0, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0 } in Excalibur, { SlipForPeakGrip: 0.5, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0, PeakGrip: 5.0 } in Genesis, Jupiter, { PeakGrip: 5.0, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0, SlipForPeakGrip: 0.5 } in Roboto.<br/>
		/// </remarks>
		ILateralGripCurve LateralGripforLargeSpinRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakingLateralGripforLargeSpinRatio: 'LateralGripCurve' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PeakGrip: 5.0, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0 } in Excalibur, { SlipForPeakGrip: 0.5, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0, PeakGrip: 5.0 } in Genesis, Jupiter, { PeakGrip: 5.0, InitialGripRate: 1.1, SlipAngleForPeakGrip: 12.0, SlipForPeakGrip: 0.5 } in Roboto.<br/>
		/// </remarks>
		ILateralGripCurve BrakingLateralGripforLargeSpinRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamberAngleForMaximumGrip: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 2.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float CamberAngleForMaximumGrip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LateralFrictionScale: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LateralFrictionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamberAngleForMinimumGrip: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 10.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float CamberAngleForMinimumGrip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumLateralDeflection: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaximumLateralDeflection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LateralRelaxationLength: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.8 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LateralRelaxationLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamberMinimumGrip: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float CamberMinimumGrip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongitudinalFrictionScale: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LongitudinalFrictionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSmoothLongCurve: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool UseSmoothLongCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TorqueRatioToSlipRatioConstant: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.5 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float TorqueRatioToSlipRatioConstant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripFactor: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 10.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float GripFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlidingGripFactor: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 10.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SlidingGripFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WheelLoadTireResponse: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float WheelLoadTireResponse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongitudinalBias: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LongitudinalBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableGrip: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 50000.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float AvailableGrip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
