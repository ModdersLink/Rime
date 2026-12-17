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

/// <summary>UIElementTextFilterDropShadow, in Havana, Warsaw.</summary>
public interface IUIElementTextFilterDropShadow : IUIElementTextFilter
{
	/// <summary>In Havana, Warsaw.</summary>
	float Angle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Color { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Distance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FineBlur { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HideObject { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool KnockOut { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Strength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float X { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Y { get; set; }
}
