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
	/// AIDefaultVehicleData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAIDefaultVehicleData :
		IAiVehicleData
	{
		/// <remarks>
		/// DrivingData: 'AILandVehicleDrivingData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0xb6174b4d: { Angle: 100.0, AngleData: 0 }, ReverseAngle: { Angle: 100.0, AngleData: 0 }, TurnCircleFwdOffset: -2.0, _field_0xc3725a64: 1.0, MaxTurnCircleSideOffset: 12.0, MinTurnCircleSideOffset: 4.0, _field_0x6fe3f6ee: 1.35, MaxRecoveryPathDistance: 50.0, _field_0xbf73286a: true } in Glacier.<br/>
		/// </remarks>
		IAILandVehicleDrivingData DrivingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakeController: 'PIDData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxErrorSum: 10.0, ErrorSumDecay: 0.05, P: 1.0, I: 0.0, MaxDTerm: 1.0, MaxOutput: 1.0, MaxPTerm: 1.0, MaxError: 1.0, D: 0.0, MaxITerm: 1.0 } in Glacier.<br/>
		/// </remarks>
		IPIDData BrakeController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleData: '_type_0x62f283e7' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0x8fc94da5: 16.0, _field_0xfeb30a23: 0.5, _field_0x362b89be: 0.75, _field_0x1e51fa21: 1.0, _field_0xc7b2daf4: 1.0, _field_0x77c442fb: false } in Glacier.<br/>
		/// </remarks>
		I_type_0x62f283e7 ThrottleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc7119139: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.1 in Glacier.<br/>
		/// </remarks>
		float _field_0xc7119139
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1ea9e0a6: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.1 in Glacier.<br/>
		/// </remarks>
		float _field_0x1ea9e0a6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
