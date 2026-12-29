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
	/// LaunchDialogsProviderEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ILaunchDialogsProviderEntityData :
		IMenuPanelItemProviderEntityData
	{
		/// <remarks>
		/// LaunchDialogs: 'LaunchDialogsCollection' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ILaunchDialogsCollection? LaunchDialogs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFinishedInitialOnboarding: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool HasFinishedInitialOnboarding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
