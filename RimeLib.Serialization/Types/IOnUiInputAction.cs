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
	/// OnUiInputAction, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IOnUiInputAction
	{
		/// <remarks>
		/// InputActionEvent: 'UiInputActionEvent' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { widgetName: "", inputActionName: "", widgetId: 0, widgetHandle: { State: 0 }, playerId: 0, inputActionType: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IUiInputActionEvent InputActionEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
