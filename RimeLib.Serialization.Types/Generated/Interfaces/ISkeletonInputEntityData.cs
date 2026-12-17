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

/// <summary>SkeletonInputEntityData, in Havana, Warsaw.</summary>
public interface ISkeletonInputEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeadPitchSensitivity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeadSmoothingFactorChangeLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeadSmoothingFactorMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeadSmoothingFactorMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeadYawSensitivity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeanSideBlockEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeanSideBlockStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeanSideBlockStartHeightOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeanSideCenterDeadZoneScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeanSideCenterDeadZoneSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeanSideLevelOutSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeanSideRecalibrationTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeanSideSensitivity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseHeadTracking { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseLeaning { get; set; }
}
