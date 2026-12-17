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

/// <summary>TextSequenceItem, in Warsaw.</summary>
public interface ITextSequenceItem : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	Vec2 ScreenPosition { get; set; }
	/// <summary>In Warsaw.</summary>
	string Text { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 TextColor { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeToShow { get; set; }
	/// <summary>In Warsaw.</summary>
	string TriggerEvent { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseEntityScreenPosition { get; set; }
}
