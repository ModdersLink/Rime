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

/// <summary>DiceUITypingInputListenerElementData, in Warsaw.</summary>
public interface IDiceUITypingInputListenerElementData : IUIElementEntityData
{
	/// <summary>In Warsaw.</summary>
	bool AbortOnEscape { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AllowMultiline { get; set; }
	/// <summary>In Warsaw.</summary>
	string DefaultText { get; set; }
	/// <summary>In Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxTextLength { get; set; }
	/// <summary>In Warsaw.</summary>
	string Title { get; set; }
}
