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

/// <summary>ArmamentData, in Havana, Venice, Warsaw.</summary>
public interface IArmamentData : IDataContainer
{
	/// <summary>In Venice.</summary>
	bool IsAntiAircraft { get; set; }
	/// <summary>In Venice.</summary>
	int ThreatLength { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITurretData> TurretData { get; set; }
}
