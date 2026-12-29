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
	/// FC_StreamingControlAspectData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_StreamingControlAspectData :
		IFC_ConversationAspectData
	{
		/// <remarks>
		/// DefaultStreamingBehavior: 'FC_ConversationStreamingBehavior' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		FC_ConversationStreamingBehavior DefaultStreamingBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
