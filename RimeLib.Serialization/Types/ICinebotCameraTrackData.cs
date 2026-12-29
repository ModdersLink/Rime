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
	/// CinebotCameraTrackData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICinebotCameraTrackData :
		ICameraTrackData
	{
		/// <remarks>
		/// DofTrack: 'DofTrackData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDofTrackData? DofTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCameraMode: 'CinebotModeData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICinebotModeData? OverrideCameraMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
