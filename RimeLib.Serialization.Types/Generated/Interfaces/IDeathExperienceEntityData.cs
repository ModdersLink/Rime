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

/// <summary>DeathExperienceEntityData, in Havana, Warsaw.</summary>
public interface IDeathExperienceEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	float AbsoluteMinFOV { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CapsuleRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CollisionEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float ForgettingKillerFovResetSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FovBlendFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InnerRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 KillerOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float KillerTrackingSmoothness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumHeightOverTerrain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OuterRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RotationBlendFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeToStopCameraOnRevive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VictimFocusingDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 VictimOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VictimOffsetVehicleMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewportHeightBlendFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewportHeightForSoldier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewportHeightForVehicle { get; set; }
}
