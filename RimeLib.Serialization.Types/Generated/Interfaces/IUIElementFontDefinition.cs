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

/// <summary>UIElementFontDefinition, in Havana, Warsaw.</summary>
public interface IUIElementFontDefinition : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Color { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUIElementTextFilter> Filters { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementFont Font { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IUIImmediateModeFontLookup> FontLookup { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LetterSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int RowSpacing { get; set; }
}
