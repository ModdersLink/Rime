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

/// <summary>SectorScanActionData, in Warsaw.</summary>
public interface ISectorScanActionData : ICommanderActionBaseData
{
	/// <summary>In Warsaw.</summary>
	float PrefabSpawnHeightOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScanFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScanRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPrefabBlueprint> UAVDronePrefabBlueprint { get; set; }
}
