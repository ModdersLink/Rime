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
	/// IncomSquadronAIDrivenLocomotionSettings, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomSquadronAIDrivenLocomotionSettings :
		IDataContainer
	{
		/// <remarks>
		/// PitchPID: 'PID' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Model: null, P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0, AdaptationRule: 0, Timeslice: 0.33, AdaptationGainPTerm: 0.0005, AdaptationGainITerm: 0.0005, AdaptationGainDTerm: 0.0001, UpdateThresholdPTerm: 0.1, UpdateThresholdITerm: 0.1, UpdateThresholdDTerm: 0.1, AlphaPTerm: 0.0, AlphaITerm: 0.0, AlphaDTerm: 0.0, MinPCoefficient: 0.1, MinICoefficient: 0.1, MinDCoefficient: 0.1, MaxPCoefficient: 10.0, MaxICoefficient: 1.0, MaxDCoefficient: 1.0, UseAdaptivePID: false } in Incom.<br/>
		/// </remarks>
		IPID PitchPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollPID: 'PID' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Model: null, P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0, AdaptationRule: 0, Timeslice: 0.33, AdaptationGainPTerm: 0.0005, AdaptationGainITerm: 0.0005, AdaptationGainDTerm: 0.0001, UpdateThresholdPTerm: 0.1, UpdateThresholdITerm: 0.1, UpdateThresholdDTerm: 0.1, AlphaPTerm: 0.0, AlphaITerm: 0.0, AlphaDTerm: 0.0, MinPCoefficient: 0.1, MinICoefficient: 0.1, MinDCoefficient: 0.1, MaxPCoefficient: 10.0, MaxICoefficient: 1.0, MaxDCoefficient: 1.0, UseAdaptivePID: false } in Incom.<br/>
		/// </remarks>
		IPID RollPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawPID: 'PID' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Model: null, P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0, AdaptationRule: 0, Timeslice: 0.33, AdaptationGainPTerm: 0.0005, AdaptationGainITerm: 0.0005, AdaptationGainDTerm: 0.0001, UpdateThresholdPTerm: 0.1, UpdateThresholdITerm: 0.1, UpdateThresholdDTerm: 0.1, AlphaPTerm: 0.0, AlphaITerm: 0.0, AlphaDTerm: 0.0, MinPCoefficient: 0.1, MinICoefficient: 0.1, MinDCoefficient: 0.1, MaxPCoefficient: 10.0, MaxICoefficient: 1.0, MaxDCoefficient: 1.0, UseAdaptivePID: false } in Incom.<br/>
		/// </remarks>
		IPID YawPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottlePID: 'PID' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Model: null, P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0, AdaptationRule: 0, Timeslice: 0.33, AdaptationGainPTerm: 0.0005, AdaptationGainITerm: 0.0005, AdaptationGainDTerm: 0.0001, UpdateThresholdPTerm: 0.1, UpdateThresholdITerm: 0.1, UpdateThresholdDTerm: 0.1, AlphaPTerm: 0.0, AlphaITerm: 0.0, AlphaDTerm: 0.0, MinPCoefficient: 0.1, MinICoefficient: 0.1, MinDCoefficient: 0.1, MaxPCoefficient: 10.0, MaxICoefficient: 1.0, MaxDCoefficient: 1.0, UseAdaptivePID: false } in Incom.<br/>
		/// </remarks>
		IPID ThrottlePID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoLevelSettings: 'IncomSquadronAIDrivenLocomotionAutoLevelSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomSquadronAIDrivenLocomotionAutoLevelSettings? AutoLevelSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSpeedForSpeedmatch: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 40.0 in Incom.<br/>
		/// </remarks>
		float MinSpeedForSpeedmatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 150.0 in Incom.<br/>
		/// </remarks>
		float MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSafeDecelerationRate: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 50.0 in Incom.<br/>
		/// </remarks>
		float MaxSafeDecelerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTurnSpeed: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float MinTurnSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTurnRateAtTopSpeed: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 30.0 in Incom.<br/>
		/// </remarks>
		float MaxTurnRateAtTopSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTurnRateAtMinSpeed: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 90.0 in Incom.<br/>
		/// </remarks>
		float MaxTurnRateAtMinSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
