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
	/// MotionMachineRecordingTrackData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineRecordingTrackData :
		IMotionMachineChannelModificationBaseTrackData
	{
		/// <remarks>
		/// RecordedChannels: 'MotionMachineRecordingTrackChannelCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { IntChannels: null, TransformChannels: null, BoolChannels: null, Vec3Channels: null, FloatChannels: null } in Glacier.<br/>
		/// </remarks>
		IMotionMachineRecordingTrackChannelCollection RecordedChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keyframes: 'MotionMachineRecordingKeyframe[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineRecordingKeyframe?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
