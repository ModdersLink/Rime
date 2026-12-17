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

/// <summary>UINPXTooltipWidgetLayout, in Havana, Warsaw.</summary>
public interface IUINPXTooltipWidgetLayout : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementAnchor Anchor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementRectExpansion Expansion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UILayoutMode LayoutMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementOffset Offset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementOffset Position { get; set; }
}
