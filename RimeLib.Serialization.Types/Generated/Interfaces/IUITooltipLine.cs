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

/// <summary>UITooltipLine, in Havana, Warsaw.</summary>
public interface IUITooltipLine : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	UIAnalogStickIconDirectionHint AnalogStickDirectionHint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIInputActionAxisDisplay Axis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HideWhenMissingIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int InputAction { get; set; }
}
