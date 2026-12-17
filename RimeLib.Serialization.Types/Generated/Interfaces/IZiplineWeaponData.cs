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

/// <summary>ZiplineWeaponData, in Havana.</summary>
public interface IZiplineWeaponData : IWeaponData
{
	/// <summary>In Havana.</summary>
	bool AllowStandPlacedBehindPlayer { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> InvalidLaunchCrosshairType { get; set; }
	/// <summary>In Havana.</summary>
	float MaxPitch { get; set; }
	/// <summary>In Havana.</summary>
	float MinDist { get; set; }
	/// <summary>In Havana.</summary>
	float MinPitch { get; set; }
	/// <summary>In Havana.</summary>
	float ObstructionCastDistance { get; set; }
	/// <summary>In Havana.</summary>
	float ObstructionCastRadius { get; set; }
	/// <summary>In Havana.</summary>
	float ObstructionHeightCheck { get; set; }
	/// <summary>In Havana.</summary>
	float StandHeightCheckDown { get; set; }
	/// <summary>In Havana.</summary>
	float StandHeightCheckUp { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ValidLaunchCrosshairType { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ZiplineOffset { get; set; }
}
