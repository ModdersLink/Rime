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
	/// BWQuestDebugSkipToPhaseEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWQuestDebugSkipToPhaseEntityData :
		IEcoQuestDebugSkipToPhaseEntityData
	{
		/// <remarks>
		/// QuestTransitionDefaults: 'QuestTransitionGlobalConfigAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IQuestTransitionGlobalConfigAsset? QuestTransitionDefaults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideTransitionStartPointName: 'TransitionStartPointName' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TransitionName: "" } in Morrison.<br/>
		/// </remarks>
		ITransitionStartPointName OverrideTransitionStartPointName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultTransition: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool UseDefaultTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
