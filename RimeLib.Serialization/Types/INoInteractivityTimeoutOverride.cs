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
	/// NoInteractivityTimeoutOverride, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface INoInteractivityTimeoutOverride :
		IGameModeSettingOverride
	{
		/// <remarks>
		/// TimeoutTime: 'TweakableFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 300.0 } in Glacier.<br/>
		/// </remarks>
		ITweakableFloat TimeoutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
