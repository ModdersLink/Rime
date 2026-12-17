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

/// <summary>FlatOutputNodeConfigData, in Havana, Warsaw.</summary>
public interface IFlatOutputNodeConfigData : IOutputNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	float Angle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsWorldAligned { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioCurve ReverbAttenuationCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReverbGain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WorldAngle { get; set; }
}
