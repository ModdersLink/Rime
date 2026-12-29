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
	/// FifaCinematicSceneSelectionEntry, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaCinematicSceneSelectionEntry
	{
		/// <remarks>
		/// CinematicSequence: 'CinematicSequenceTimelineData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { CinematicInstance: null, PremiereNodeId: "", TimelineName: "", ShotDescription: "", CooldownSetting: 0, TimelineEndTime: 0.0, TimelineStartTime: 0.0, CooldownDisregardStartEndTimes: false } in FC25, { CinematicInstance: null, ShotDescription: "", PremiereNodeId: "", TimelineName: "", SkipShotWindow: 0.0, CooldownGroup: 0, TimelineStartTime: 0.0, TimelineEndTime: 0.0, CooldownSetting: 0, CooldownDisregardStartEndTimes: false } in FC26.<br/>
		/// </remarks>
		ICinematicSequenceTimelineData CinematicSequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		uint Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
