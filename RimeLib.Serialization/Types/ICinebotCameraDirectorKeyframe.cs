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
	/// CinebotCameraDirectorKeyframe, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface ICinebotCameraDirectorKeyframe :
		ICameraDirectorKeyframe
	{
		/// <remarks>
		/// Transition: 'CinebotTransitionData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ICinebotTransitionData? Transition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AspectRatio: 'EnforcedAspectRatio' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1 in Contact.<br/>
		/// </remarks>
		new EnforcedAspectRatio AspectRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FramesToFreeze: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int FramesToFreeze
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecalculateCinebot: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool RecalculateCinebot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
