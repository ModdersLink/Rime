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
	/// MotionMachineKeyframedVec3ChannelControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineKeyframedVec3ChannelControllerData :
		IMotionMachineBaseControllerData
	{
		/// <remarks>
		/// Tracks: 'MotionMachineVec3TrackData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineVec3TrackData> Tracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
