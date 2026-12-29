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
	/// OnUiDataChanged, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IOnUiDataChanged
	{
		/// <remarks>
		/// DataChangedEvents: 'UiDataChangedEventsArray' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Events: null } in FC25, FC26.<br/>
		/// </remarks>
		IUiDataChangedEventsArray DataChangedEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
