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
	/// OnUiViewTransition, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IOnUiViewTransition
	{
		/// <remarks>
		/// ViewTransitionEvent: 'UiViewTransitionEvent' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { widgetId: 0, widgetHandle: { State: 0 }, viewName: "", viewTransitionType: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IUiViewTransitionEvent ViewTransitionEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
