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

/// <summary>BFUIElement3SliceStatbarAlignedStyle, in Havana, Warsaw.</summary>
public interface IBFUIElement3SliceStatbarAlignedStyle : IBFUIElement3SliceStatbarStyle
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Color { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementAlignment HorizontalAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Invert { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Vertical { get; set; }
}
