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
	/// MotionMachineKeyframedIntChannelControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineKeyframedIntChannelControllerData :
		IMotionMachineBaseControllerData
	{
		/// <remarks>
		/// Tracks: 'MotionMachineIntTrackData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineIntTrackData> Tracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
