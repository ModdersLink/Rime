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
	/// SquadronAIDrivenLocomotionSettings, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISquadronAIDrivenLocomotionSettings :
		IDataContainer
	{
		/// <remarks>
		/// PitchPID: 'PID' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Walrus.<br/>
		/// </remarks>
		IPID PitchPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollPID: 'PID' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Walrus.<br/>
		/// </remarks>
		IPID RollPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawPID: 'PID' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Walrus.<br/>
		/// </remarks>
		IPID YawPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottlePID: 'PID' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Walrus.<br/>
		/// </remarks>
		IPID ThrottlePID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSpeedForSpeedmatch: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 40.0 in Walrus.<br/>
		/// </remarks>
		float MinSpeedForSpeedmatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 150.0 in Walrus.<br/>
		/// </remarks>
		float MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSafeDecelerationRate: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 50.0 in Walrus.<br/>
		/// </remarks>
		float MaxSafeDecelerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTurnSpeed: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float MinTurnSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTurnRateAtTopSpeed: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 30.0 in Walrus.<br/>
		/// </remarks>
		float MaxTurnRateAtTopSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTurnRateAtMinSpeed: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 90.0 in Walrus.<br/>
		/// </remarks>
		float MaxTurnRateAtMinSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
