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
	/// CinebitSpectatorCameraData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICinebitSpectatorCameraData :
		ITargetCameraData
	{
		/// <remarks>
		/// DefaultCameraTransition: 'CinebitTransitionData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitTransitionData? DefaultCameraTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraTransitions: 'CinebitSpectatorCameraTransitionData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ICinebitSpectatorCameraTransitionData?> CameraTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDirector: 'SpectatorCinebitDirectorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ISpectatorCinebitDirectorData? DefaultDirector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
