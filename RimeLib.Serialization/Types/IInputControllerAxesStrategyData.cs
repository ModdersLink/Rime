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
	/// InputControllerAxesStrategyData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IInputControllerAxesStrategyData :
		IInputControllerStrategyData
	{
		/// <remarks>
		/// YawAxisInputData: 'InputControllerAxesStrategyAxisInputData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Input: null, SpeedRatio: 1.0 } in Contact.<br/>
		/// </remarks>
		IInputControllerAxesStrategyAxisInputData YawAxisInputData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAxisInputData: 'InputControllerAxesStrategyAxisInputData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Input: null, SpeedRatio: 1.0 } in Contact.<br/>
		/// </remarks>
		IInputControllerAxesStrategyAxisInputData PitchAxisInputData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OdometerDefaultFOV: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 50.0 in Contact.<br/>
		/// </remarks>
		float OdometerDefaultFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Odometer: 'OdometerData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IOdometerData? Odometer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseOdometer: 'OdometerData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IOdometerData? MouseOdometer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowOverride: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool AllowOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableInputFriction: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool EnableInputFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
