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

/// <summary>UIOptionsConsoleControlsWidgetData, in Havana, Warsaw.</summary>
public interface IUIOptionsConsoleControlsWidgetData : IUIOptionsListWidgetData
{
	/// <summary>In Havana, Warsaw.</summary>
	UIOptionsConsoleControlsShown DefaultMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string DefaultTitle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIOptionsConsoleControlsTextFieldMappings HeliMappings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIOptionsConsoleControlsTextFieldMappings JetMappings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<UIOptionsConsoleControlsShown> Modes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIOptionsConsoleControlsTextFieldMappings SoldierMappings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIOptionsConsoleControlsTextFieldMappings VehicleMappings { get; set; }
}
