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

/// <summary>UINPXMenuTooltipLine, in Havana, Warsaw.</summary>
public interface IUINPXMenuTooltipLine : IUINPXLine
{
	/// <summary>In Havana, Warsaw.</summary>
	UIInputActionAxisDisplay Axis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIInputAction InputAction { get; set; }
}
