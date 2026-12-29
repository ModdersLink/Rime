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
	/// AudioCrowdAnimationMap, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAudioCrowdAnimationMap :
		IAsset
	{
		/// <remarks>
		/// RushModeAudioCrowdAnimationLookup: 'AudioCrowdAnimation[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IAudioCrowdAnimation> RushModeAudioCrowdAnimationLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioCrowdAnimationLookup: 'AudioCrowdAnimation[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IAudioCrowdAnimation> AudioCrowdAnimationLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSFAudioCrowdAnimationLookup: 'AudioCrowdAnimation[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IAudioCrowdAnimation> SSFAudioCrowdAnimationLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
