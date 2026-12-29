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
	/// ReplayExtSettings, declared in Dingo, Dingo_1.0.32.5, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
	/// </remarks>
	public interface IReplayExtSettings :
		ISystemSettings
	{
		/// <remarks>
		/// ReplayControllerSettings: 'ReplayControllerSettings' in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: { MaxSpeedMultiplier: 4.0, PlaySpeed: 2.0, MinSpeedMultiplier: 0.125, SpeedAdjustmentFactor: 2.0 } in Dingo, { MaxSpeedMultiplier: 4.0, MinSpeedMultiplier: 0.125, PlaySpeed: 2.0, SpeedAdjustmentFactor: 2.0 } in Dingo_1.0.32.5, { SpeedAdjustmentFactor: 2.0, PlaySpeed: 2.0, MaxSpeedMultiplier: 4.0, MinSpeedMultiplier: 0.125 } in FC26.<br/>
		/// </remarks>
		IReplayControllerSettings ReplayControllerSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
