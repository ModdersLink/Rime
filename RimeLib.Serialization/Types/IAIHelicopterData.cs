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
	/// AIHelicopterData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAIHelicopterData :
		IAiVehicleData
	{
		/// <remarks>
		/// PitchController: 'PIDData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxErrorSum: 10.0, ErrorSumDecay: 0.05, P: 1.0, I: 0.0, MaxDTerm: 1.0, MaxOutput: 1.0, MaxPTerm: 1.0, MaxError: 1.0, D: 0.0, MaxITerm: 1.0 } in Glacier.<br/>
		/// </remarks>
		IPIDData PitchController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawController: 'PIDData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxErrorSum: 10.0, ErrorSumDecay: 0.05, P: 1.0, I: 0.0, MaxDTerm: 1.0, MaxOutput: 1.0, MaxPTerm: 1.0, MaxError: 1.0, D: 0.0, MaxITerm: 1.0 } in Glacier.<br/>
		/// </remarks>
		IPIDData YawController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollController: 'PIDData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxErrorSum: 10.0, ErrorSumDecay: 0.05, P: 1.0, I: 0.0, MaxDTerm: 1.0, MaxOutput: 1.0, MaxPTerm: 1.0, MaxError: 1.0, D: 0.0, MaxITerm: 1.0 } in Glacier.<br/>
		/// </remarks>
		IPIDData RollController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleController: 'PIDData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxErrorSum: 10.0, ErrorSumDecay: 0.05, P: 1.0, I: 0.0, MaxDTerm: 1.0, MaxOutput: 1.0, MaxPTerm: 1.0, MaxError: 1.0, D: 0.0, MaxITerm: 1.0 } in Glacier.<br/>
		/// </remarks>
		IPIDData ThrottleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationFactor: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.2 in Glacier.<br/>
		/// </remarks>
		float AccelerationFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DragFactor: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.15 in Glacier.<br/>
		/// </remarks>
		float DragFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredLandingRadius: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float RequiredLandingRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimYawMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 15.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AimYawMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimPitchMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 15.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AimPitchMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxYSpeed: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 40.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MaxYSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc87288d9: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2.0 in Kingston.<br/>
		/// </remarks>
		float _field_0xc87288d9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchRollMultiplier: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float PitchRollMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawMultiplier: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float YawMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
