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
	/// EcsEventTrackKeyframeData, declared in Dingo, Dingo_1.0.32.5, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26.<br/>
	/// </remarks>
	public interface IEcsEventTrackKeyframeData :
		ITimelineOverrideKeyframe
	{
		/// <remarks>
		/// Delay: 'EventDelay' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { DelayType: 1, Seconds: 0.0, Frames: 0 } in Dingo, { Seconds: 0.0, DelayType: 1, Frames: 0 } in Dingo_1.0.32.5, { Frames: 0, DelayType: 0, Seconds: 0.0 } in FC26.<br/>
		/// </remarks>
		IEventDelay Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
