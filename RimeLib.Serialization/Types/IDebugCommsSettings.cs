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
	/// DebugCommsSettings, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IDebugCommsSettings :
		ISystemSettings
	{
		/// <remarks>
		/// CommsSystemDebugSwitchEnabled: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool CommsSystemDebugSwitchEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommsSystemDebugSwitchForOfflineEnabled: 'Boolean' in FC25.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool CommsSystemDebugSwitchForOfflineEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
