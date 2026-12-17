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

/// <summary>EqualizerSettings, in Havana, Venice, Warsaw.</summary>
public interface IEqualizerSettings : IDataContainer
{
	float HighShelfFrequency { get; set; }
	float HighShelfGain { get; set; }
	float HpCutoffFrequency { get; set; }
	float LowShelfFrequency { get; set; }
	float LowShelfGain { get; set; }
}
