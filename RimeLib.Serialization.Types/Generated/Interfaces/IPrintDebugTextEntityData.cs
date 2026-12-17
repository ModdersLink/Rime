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

/// <summary>PrintDebugTextEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPrintDebugTextEntityData : IEntityData
{
	bool Enabled { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 ScreenPosition { get; set; }
	string Text { get; set; }
	Vec3 TextColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeToShow { get; set; }
}
