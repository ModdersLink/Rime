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

/// <summary>UIHeightIndicator, in Havana.</summary>
public interface IUIHeightIndicator : IAsset
{
	/// <summary>In Havana.</summary>
	float HeightAboveThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float HeightBelowThreshold { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 HeightDownIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	float HeightIconBlinkRate { get; set; }
	/// <summary>In Havana.</summary>
	string HeightIconName { get; set; }
	/// <summary>In Havana.</summary>
	float HeightIconScale { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 HeightUpIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDrawDistance2D { get; set; }
}
