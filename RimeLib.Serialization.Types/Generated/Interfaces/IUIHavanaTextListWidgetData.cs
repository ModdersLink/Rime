///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>UIHavanaTextListWidgetData, in Havana.</summary>
public interface IUIHavanaTextListWidgetData : IUITextListWidgetData
{
	/// <summary>In Havana.</summary>
	List<IUIHavanaTextListEntry> Entries { get; set; }
	/// <summary>In Havana.</summary>
	UIInputAction TriggerAction { get; set; }
}
