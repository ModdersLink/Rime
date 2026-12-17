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

/// <summary>EffectManagerSettings, in Venice.</summary>
public interface IEffectManagerSettings : ISystemSettings
{
	/// <summary>In Venice.</summary>
	uint EffectQuality { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxNewEffectsPerFrameCount { get; set; }
	/// <summary>In Venice.</summary>
	uint SizeToGrowNewEffectsContainer { get; set; }
}
