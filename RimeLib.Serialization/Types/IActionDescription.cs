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
	/// ActionDescription, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface IActionDescription
	{
		/// <remarks>
		/// Action: 'CommanderActionType' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		CommanderActionType Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultText: 'UIElementText' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Sid: "", Entries: null, VerticalAlignment: 2, HorizonalAlignment: 2, Multiline: false, Wordwrap: false } in Havana.<br/>
		/// </remarks>
		IUIElementText DefaultText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextSpecificText: 'ContextualActionDescriptionBase[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IContextualActionDescriptionBase?> ContextSpecificText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
