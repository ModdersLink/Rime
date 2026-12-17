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

/// <summary>UIOptionSelectorWidgetData, in Warsaw.</summary>
public interface IUIOptionSelectorWidgetData : IUIPageChildWidgetData
{
	/// <summary>In Warsaw.</summary>
	float BlinkFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	float FlashTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinAlpha { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> OptionValues { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> Options { get; set; }
}
