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
	/// CraniumPopupClosedEvent, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface ICraniumPopupClosedEvent
	{
		/// <remarks>
		/// PopupData: 'CraniumPopupClosedEventData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { StringData: "", ButtonActionType: 0, PopupId: 0, IntData: 0 } in FC26.<br/>
		/// </remarks>
		ICraniumPopupClosedEventData PopupData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
