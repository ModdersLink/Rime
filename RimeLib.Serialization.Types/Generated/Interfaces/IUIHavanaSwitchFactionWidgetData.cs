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

/// <summary>UIHavanaSwitchFactionWidgetData, in Havana.</summary>
public interface IUIHavanaSwitchFactionWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	string FactionElementName { get; set; }
	/// <summary>In Havana.</summary>
	string PromptElementName { get; set; }
	/// <summary>In Havana.</summary>
	string PromptLabelElementName { get; set; }
	/// <summary>In Havana.</summary>
	UIInputAction SwitchFactionInputAction { get; set; }
}
