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

/// <summary>DiceUIMouseInputListenerElementData, in Warsaw.</summary>
public interface IDiceUIMouseInputListenerElementData : IUIElementEntityData
{
	/// <summary>In Warsaw.</summary>
	bool ConsumeInput { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FullScreen { get; set; }
	/// <summary>In Warsaw.</summary>
	UIMouseButton MouseButton { get; set; }
}
