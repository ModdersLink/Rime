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
	/// MotionMachineSequenceRecorderKeyframe, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineSequenceRecorderKeyframe :
		ITimelineKeyframeData
	{
		/// <remarks>
		/// RecordingData: 'SequenceRecorderDataAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISequenceRecorderDataAsset? RecordingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
