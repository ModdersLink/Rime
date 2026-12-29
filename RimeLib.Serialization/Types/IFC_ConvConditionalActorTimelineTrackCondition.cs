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
	/// FC_ConvConditionalActorTimelineTrackCondition, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IFC_ConvConditionalActorTimelineTrackCondition :
		IFC_ConversationBoolProvider
	{
		/// <remarks>
		/// ConditionalActor: 'FC_ConvActor' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFC_ConvActor? ConditionalActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
