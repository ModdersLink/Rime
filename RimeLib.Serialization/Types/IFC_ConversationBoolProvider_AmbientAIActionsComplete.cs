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
	/// FC_ConversationBoolProvider_AmbientAIActionsComplete, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IFC_ConversationBoolProvider_AmbientAIActionsComplete :
		IFC_ConversationBoolProvider
	{
		/// <remarks>
		/// Actor: 'FC_ConvActor' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFC_ConvActor? Actor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredState: 'FC_AIActionState' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		FC_AIActionState DesiredState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
