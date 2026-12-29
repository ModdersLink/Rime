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
	/// UIHavanaTextListWidgetData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUIHavanaTextListWidgetData :
		IUITextListWidgetData
	{
		/// <remarks>
		/// Entries: 'UIHavanaTextListEntry[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IUIHavanaTextListEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerAction: 'UIInputAction' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 6 in Havana.<br/>
		/// </remarks>
		UIInputAction TriggerAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
