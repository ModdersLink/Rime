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
	/// HeavyPlanePilotEntityData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IHeavyPlanePilotEntityData :
		IPilotEntityData
	{
		/// <remarks>
		/// MaxRollAngle: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 60.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MaxRollAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawAngleDiffForMaxRollAngle: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 30.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float YawAngleDiffForMaxRollAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquaredRollAngleCurve: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SquaredRollAngleCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchPID: 'PID' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new IPID PitchPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawPID: 'PID' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new IPID YawPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollPID: 'PID' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new IPID RollPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottlePID: 'PID' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new IPID ThrottlePID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPitchAngleDiff: 'Float32' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Whiteshark.<br/>
		/// Default: 5.0 in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new float MaxPitchAngleDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxYawAngleDiff: 'Float32' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Whiteshark.<br/>
		/// Default: 5.0 in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new float MaxYawAngleDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'Float32' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Whiteshark.<br/>
		/// Default: 75.0 in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new float MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumPitchVelocity: 'Float32' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Whiteshark.<br/>
		/// Default: 5.0 in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new float MaximumPitchVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumYawVelocity: 'Float32' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Whiteshark.<br/>
		/// Default: 10.0 in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new float MaximumYawVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoLevelOutRoll: 'Boolean' in Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Whiteshark.<br/>
		/// Default: true in Tunguska, Whiteshark.<br/>
		/// </remarks>
		new bool AutoLevelOutRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
