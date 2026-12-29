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
	/// FootballMetaMorphSettingsControlData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballMetaMorphSettingsControlData :
		IEntityData
	{
		/// <remarks>
		/// MaxScheduledBlendJobs: 'PlatformScalableInt' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Default: 40, Ios: 40, Ps5: 4096, Nx: 40, Ps4: 40, Xbsx: 40, Linux: 40, Xb1: 40, Android: 40, Osx: 40 } in Madden25, { Ios: 40, Default: 40, Xbsx: 40, Osx: 40, Xb1: 40, Ps5: 4096, Sprout: 40, Nx: 40, Ps4: 40, Android: 40, Linux: 40 } in Madden26.<br/>
		/// </remarks>
		IPlatformScalableInt MaxScheduledBlendJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
