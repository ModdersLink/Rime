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
	/// CrowdsBridgeData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICrowdsBridgeData :
		IAudioContextBridgeData
	{
		/// <remarks>
		/// AudioCrowdAnimations: 'AudioCrowdAnimationMap' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAudioCrowdAnimationMap? AudioCrowdAnimations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdsEventSystem: 'BoxOfficeEventSystemDescription' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBoxOfficeEventSystemDescription? CrowdsEventSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
