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
	/// OnUiFocusChanged, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IOnUiFocusChanged
	{
		/// <remarks>
		/// FocusChangedEvent: 'UiFocusChangedEvent' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { widgetId: 0, widgetHandle: { State: 0 }, focusChangedEventType: 0, playerId: 0 } in FC25.<br/>
		/// </remarks>
		IUiFocusChangedEvent FocusChangedEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
