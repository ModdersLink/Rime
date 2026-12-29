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
	/// AILandVehicleTuningLocomotion, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// Default of AILocomotion._field_0xac643dff: true in Glacier.<br/>
	/// </remarks>
	public interface IAILandVehicleTuningLocomotion :
		IAILocomotion
	{
		/// <remarks>
		/// CurrentGearChannel: 'MotionMachinePublicIntChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicIntChannelData? CurrentGearChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
