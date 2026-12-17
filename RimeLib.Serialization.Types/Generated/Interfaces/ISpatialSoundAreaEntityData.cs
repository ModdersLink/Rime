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

/// <summary>SpatialSoundAreaEntityData, in Havana.</summary>
public interface ISpatialSoundAreaEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BigWorld { get; set; }
	/// <summary>In Havana.</summary>
	bool FacePlayerEnabled { get; set; }
	/// <summary>In Havana.</summary>
	FadeCurveType FadeCurve { get; set; }
	/// <summary>In Havana.</summary>
	float FadeWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnoreVerticalFadeWidth { get; set; }
	/// <summary>In Havana.</summary>
	bool IsActive { get; set; }
	/// <summary>In Havana.</summary>
	uint Priority { get; set; }
	/// <summary>In Havana.</summary>
	float ProximityMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Sound { get; set; }
	/// <summary>In Havana.</summary>
	bool UsePriority { get; set; }
}
