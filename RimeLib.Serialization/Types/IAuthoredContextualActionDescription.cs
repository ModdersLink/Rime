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
	/// AuthoredContextualActionDescription, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IAuthoredContextualActionDescription :
		IContextualActionDescriptionBase
	{
		/// <remarks>
		/// OverrideText: 'UIElementText' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Sid: "", Entries: null, VerticalAlignment: 2, HorizonalAlignment: 2, Multiline: false, Wordwrap: false } in Havana.<br/>
		/// </remarks>
		IUIElementText OverrideText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
