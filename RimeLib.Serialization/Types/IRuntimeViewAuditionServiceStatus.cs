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
	/// RuntimeViewAuditionServiceStatus, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | ValueType in FC25, Madden25.<br/>
	/// </remarks>
	public interface IRuntimeViewAuditionServiceStatus
	{
		/// <remarks>
		/// AuditionStatus: 'RuntimeViewAuditionStatus' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable in FC25, Madden25.<br/>
		/// Default: { AnimatableTrajectories: null, _field_0xde928db9: 0.0, _field_0x3f4825d4: 0.0, Phase: 0.0, _field_0xe0644df9: 0.0, PlaybackTick: 0.0, _field_0xd3a03725: 0.0, _field_0x5fe5920f: 0.0, _field_0x09a298c5: 0.0, _field_0xf3ef2725: false, _field_0x8fb1b8b8: false, IsLooping: false } in Dingo, { AnimatableTrajectories: null, Phase: 0.0, TotalNumTicks: 0.0, ReplayEndTick: 0.0, TicksPerPhase: 0.0, ReplayStartTick: 0.0, TicksRemaining: 0.0, PlaybackTick: 0.0, OriginTick: 0.0, IsReplaying: false, IsLooping: false, IsSubjectLooping: false } in Dingo_1.0.32.5, { AnimatableTrajectories: null, TicksPerPhase: 0.0, Phase: 0.0, OriginTick: 0.0, PlaybackTick: 0.0, ReplayEndTick: 0.0, ReplayStartTick: 0.0, TicksRemaining: 0.0, TotalNumTicks: 0.0, IsReplaying: false, IsLooping: false, IsSubjectLooping: false } in FC26, Madden26, { AnimatableTrajectories: null, ReplayEndTick: 0.0, OriginTick: 0.0, TotalNumTicks: 0.0, TicksPerPhase: 0.0, TicksRemaining: 0.0, ReplayStartTick: 0.0, PlaybackTick: 0.0, Phase: 0.0, IsReplaying: false, IsLooping: false, IsSubjectLooping: false } in Glacier.<br/>
		/// </remarks>
		IRuntimeViewAuditionStatus AuditionStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplayStatus: 'RuntimeViewAuditionReplayStatus' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { PlaybackTick: 0.0, StartTick: 0.0, EndTick: 0.0, PlaybackScale: 0.0, _field_0x4b7028c0: false, _field_0x6948ae20: false, _field_0xb14d021f: false, _field_0x940ded5e: false } in Dingo, { EndTick: 0.0, StartTick: 0.0, PlaybackScale: 0.0, PlaybackTick: 0.0, IsPlaybackEnabled: false, IsRecordingEnabled: false, AreAnyAnimatables: false, IsSimPaused: false } in Dingo_1.0.32.5, { PlaybackTick: 0.0, EndTick: 0.0, PlaybackScale: 0.0, StartTick: 0.0, AreAnyAnimatables: false, IsPlaybackEnabled: false, IsSimPaused: false, IsRecordingEnabled: false } in FC26, Madden26, { PlaybackTick: 0.0, StartTick: 0.0, PlaybackScale: 0.0, EndTick: 0.0, AreAnyAnimatables: false, IsRecordingEnabled: false, IsSimPaused: false, IsPlaybackEnabled: false } in Glacier.<br/>
		/// </remarks>
		IRuntimeViewAuditionReplayStatus ReplayStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateCount: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		int UpdateCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAuditionActive: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool IsAuditionActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
