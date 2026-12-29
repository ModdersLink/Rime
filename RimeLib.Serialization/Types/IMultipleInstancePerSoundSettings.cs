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
	/// MultipleInstancePerSoundSettings, declared in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IMultipleInstancePerSoundSettings :
		ISentencePlayerPlaybackSettings
	{
		/// <remarks>
		/// MinBusyTime: 'Float32' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		float MinBusyTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxActiveSoundPatchInstances: 'Int32' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		int MaxActiveSoundPatchInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
