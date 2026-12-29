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
	/// CraniumPopupRequestEvent, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface ICraniumPopupRequestEvent
	{
		/// <remarks>
		/// PopupData: 'CraniumPopupEventData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { StringData: "", PopupId: 0, IntData: 0 } in FC26.<br/>
		/// </remarks>
		ICraniumPopupEventData PopupData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
