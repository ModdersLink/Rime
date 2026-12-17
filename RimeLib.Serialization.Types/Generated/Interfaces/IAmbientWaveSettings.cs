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

/// <summary>AmbientWaveSettings, in Havana, Warsaw.</summary>
public interface IAmbientWaveSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float FoamHalfLife { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FoamMaxValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FoamThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LargeWaveReduction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinWavelength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WaveAmplitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISplineCurve WindDistribution { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindSpeed { get; set; }
}
