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

/// <summary>DiceUIAnalogPadInputListenerElementData, in Warsaw.</summary>
public interface IDiceUIAnalogPadInputListenerElementData : IUIElementEntityData
{
	/// <summary>In Warsaw.</summary>
	DiceUIAnalogPadType AnalogPadType { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ConsumeInput { get; set; }
}
