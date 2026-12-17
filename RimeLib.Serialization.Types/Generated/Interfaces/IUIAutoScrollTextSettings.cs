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

/// <summary>UIAutoScrollTextSettings, in Havana, Warsaw.</summary>
public interface IUIAutoScrollTextSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float FullyScrolledWaitTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxScrollTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NoScrollWaitTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PixelsPerSecond { get; set; }
	/// <summary>In Havana.</summary>
	bool ScaleScrollSpeedByTextHeight { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollWrapSpacingFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScrollbackMultiplier { get; set; }
}
