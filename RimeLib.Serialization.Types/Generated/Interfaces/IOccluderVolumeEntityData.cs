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

/// <summary>OccluderVolumeEntityData, in Havana, Venice, Warsaw.</summary>
public interface IOccluderVolumeEntityData : ISpatialEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float CoverageValue { get; set; }
	bool OccluderHighPriority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OccluderIsConservative { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Visible { get; set; }
}
