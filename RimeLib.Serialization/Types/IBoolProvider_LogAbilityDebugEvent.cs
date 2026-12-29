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
	/// BoolProvider_LogAbilityDebugEvent, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_LogAbilityDebugEvent :
		IBoolProvider
	{
		/// <remarks>
		/// Settings: 'LogAbilityDebugEventProviderSettings' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { OnProviderFailureEventMessage: "", GearEntity: null, TargetEntity: null, OnProviderSuccessEventMessage: "", SubjectEntity: null, OnProviderFailureEventType: 0, OnProviderSuccessEventType: 0, LogEventOnProviderFailure: true, LogEventOnProviderSuccess: true } in Morrison.<br/>
		/// </remarks>
		ILogAbilityDebugEventProviderSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Provider: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? Provider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
