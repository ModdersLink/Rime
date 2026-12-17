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

/// <summary>UIListItem, in Venice.</summary>
public interface IUIListItem : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	IUIDataSourceInfo DataUpdate { get; set; }
	/// <summary>In Venice.</summary>
	bool DefaultIsEnabled { get; set; }
	/// <summary>In Venice.</summary>
	bool DefaultIsVisible { get; set; }
	/// <summary>In Venice.</summary>
	IUIDataSourceInfo IsEnabled { get; set; }
	/// <summary>In Venice.</summary>
	IUIDataSourceInfo IsVisible { get; set; }
	/// <summary>In Venice.</summary>
	string Label { get; set; }
	/// <summary>In Venice.</summary>
	IUIDataSourceInfo ToggleItems { get; set; }
}
