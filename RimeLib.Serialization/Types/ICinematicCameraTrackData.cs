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
	/// CinematicCameraTrackData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICinematicCameraTrackData :
		ICameraTrackData
	{
		/// <remarks>
		/// DofTrack: 'DofTrackData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IDofTrackData? DofTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
