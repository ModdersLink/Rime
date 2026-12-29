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
	/// FC_ConversationSubchooserType, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_ConversationSubchooserType :
		IFC_ConversationChooserType
	{
		/// <remarks>
		/// SubChooserCaption: 'BWLocalizedStringReference' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference SubChooserCaption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackCaption: 'BWLocalizedStringReference' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference BackCaption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
