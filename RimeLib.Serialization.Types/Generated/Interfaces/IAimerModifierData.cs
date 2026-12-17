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

/// <summary>AimerModifierData, in Venice, Warsaw.</summary>
public interface IAimerModifierData : IAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	float LookSpeedMultiplier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OnlyInSupportedShooting { get; set; }
}
