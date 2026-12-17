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

/// <summary>TrackingDartComponentData, in Havana.</summary>
public interface ITrackingDartComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	bool IsAffectedByRFJammer { get; set; }
	/// <summary>In Havana.</summary>
	float Lifetime { get; set; }
}
