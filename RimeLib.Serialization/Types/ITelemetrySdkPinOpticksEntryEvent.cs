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
	/// TelemetrySdkPinOpticksEntryEvent, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinOpticksEntryEvent :
		ITelemetrySDKPinEvent
	{
		/// <summary>
		/// The type of TelemetrySdkPinOpticksEntryEvent.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from FC25.<br/>
		/// uint: 'UInt32' from FC26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(ushort, uint);

		/// <remarks>
		/// matchType: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint matchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// numHighlights: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint numHighlights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityPublishMatchRecap: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint activityPublishMatchRecap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityPublishReplay: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint activityPublishReplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityPublishHighlight: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint activityPublishHighlight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityGameplayRewind: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint activityGameplayRewind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewMatchRecap: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint activityViewMatchRecap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewInstantReplay: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint activityViewInstantReplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewPreset: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint activityViewPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gameTime: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint gameTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityPublishPhoto: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		uint activityPublishPhoto
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in FC25, 'UInt32' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isHalfTime: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		bool isHalfTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isFullTime: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		bool isFullTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewDurationProMode: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float activityViewDurationProMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activitySegmentMove: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activitySegmentMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityEffectChange: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activityEffectChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activitySegmentTrim: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activitySegmentTrim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityCustomEffectChange: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activityCustomEffectChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewDurationOpticks: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float activityViewDurationOpticks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewDurationBasicMode: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float activityViewDurationBasicMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewDurationRewind: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float activityViewDurationRewind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityCameraChange: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activityCameraChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activitySegmentDuplicate: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activitySegmentDuplicate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewDurationHome: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float activityViewDurationHome
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activitySpeedChange: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activitySpeedChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activitySegmetSlice: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activitySegmetSlice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activitySegmentDelete: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activitySegmentDelete
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewDurationPhotoMode: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float activityViewDurationPhotoMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewDurationPresets: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float activityViewDurationPresets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityViewDurationRecap: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float activityViewDurationRecap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityFilterChange: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		uint activityFilterChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
