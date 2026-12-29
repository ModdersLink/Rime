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
	/// AIHelicopterLocomotion, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAIHelicopterLocomotion :
		IAILocomotion
	{
		/// <remarks>
		/// CurrentRpmChannel: 'MotionMachinePublicFloatChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicFloatChannelData? CurrentRpmChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRpm: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 284.0 in Glacier.<br/>
		/// </remarks>
		float MaxRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
