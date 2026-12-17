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

/// <summary>SmokeJammingData, in Havana, Venice, Warsaw.</summary>
public interface ISmokeJammingData : IEbxSerializable
{
	bool EnableSmokeJamming { get; set; }
	bool JammingPositionIsLocationDependent { get; set; }
	float JammingTime { get; set; }
	float MaxRadius { get; set; }
	float MinRadius { get; set; }
	bool ReportJammedBasedOnStartPosition { get; set; }
	float TargetUpdateTime { get; set; }
}
