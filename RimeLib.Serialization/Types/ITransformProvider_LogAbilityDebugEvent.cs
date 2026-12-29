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
	/// TransformProvider_LogAbilityDebugEvent, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITransformProvider_LogAbilityDebugEvent :
		ITransformProvider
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
		/// Provider: 'TransformProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITransformProvider? Provider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendOnlyTransformTranslation: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool AppendOnlyTransformTranslation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
