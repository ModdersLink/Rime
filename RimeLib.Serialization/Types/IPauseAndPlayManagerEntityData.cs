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
	/// PauseAndPlayManagerEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IPauseAndPlayManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// DefaultTransitionTime: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.5 in DAI.<br/>
		/// </remarks>
		float DefaultTransitionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InspectorData: 'PauseAndPlayInspectorEntityData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IPauseAndPlayInspectorEntityData? InspectorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingVFX: 'EffectBlueprint' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IEffectBlueprint? TargetingVFX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngageTransitionTime: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.5 in DAI.<br/>
		/// </remarks>
		float EngageTransitionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathLineData: 'PauseAndPlayPathLineData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IPauseAndPlayPathLineData> PathLineData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputOverride: 'EntryInputOverrideData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { InputMapping: null } in DAI.<br/>
		/// </remarks>
		IEntryInputOverrideData InputOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
