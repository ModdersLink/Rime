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

/// <summary>CarriableTrackerEntityData, in Havana.</summary>
public interface ICarriableTrackerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AllowCarriedIconTintEnemy { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowDeliveredIconTintEnemy { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowDroppedIconTintEnemy { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowHomeIconTintEnemy { get; set; }
	/// <summary>In Havana.</summary>
	float CarriedIconHudPixelOffsetY { get; set; }
	/// <summary>In Havana.</summary>
	string CarriedIconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 CarriedIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	TeamId CarriedIconOwnerTeam { get; set; }
	/// <summary>In Havana.</summary>
	bool CarriedIconRelativeToNameTag { get; set; }
	/// <summary>In Havana.</summary>
	float CarriedScoreboardIconMargin { get; set; }
	/// <summary>In Havana.</summary>
	string CarriedScoreboardIconName { get; set; }
	/// <summary>In Havana.</summary>
	float CarriedScoreboardIconScale { get; set; }
	/// <summary>In Havana.</summary>
	string CarriedStatusIconName { get; set; }
	/// <summary>In Havana.</summary>
	float CarriedVehiclePassengerIconMargin { get; set; }
	/// <summary>In Havana.</summary>
	string CarriedVehiclePassengerIconName { get; set; }
	/// <summary>In Havana.</summary>
	float CarriedVehiclePassengerIconScale { get; set; }
	/// <summary>In Havana.</summary>
	float CarrierOOBSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float CarrierSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DefaultIconBehavior { get; set; }
	/// <summary>In Havana.</summary>
	string DeliveredIconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 DeliveredIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	TeamId DeliveredIconOwnerTeam { get; set; }
	/// <summary>In Havana.</summary>
	float DeliveredStatusIconAlpha { get; set; }
	/// <summary>In Havana.</summary>
	string DeliveredStatusIconName { get; set; }
	/// <summary>In Havana.</summary>
	float DropRaycastMaxLength { get; set; }
	/// <summary>In Havana.</summary>
	string DroppedIconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 DroppedIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	TeamId DroppedIconOwnerTeam { get; set; }
	/// <summary>In Havana.</summary>
	string DroppedStatusIconName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HeightIndicator { get; set; }
	/// <summary>In Havana.</summary>
	string HomeIconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 HomeIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	TeamId HomeIconOwnerTeam { get; set; }
	/// <summary>In Havana.</summary>
	string HomeStatusIconName { get; set; }
	/// <summary>In Havana.</summary>
	string IconText { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 IconTextHudPixelOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 IconTextMapPixelOffset { get; set; }
	/// <summary>In Havana.</summary>
	float MaxDropOffset { get; set; }
	/// <summary>In Havana.</summary>
	float MinReacquireForScoreTime { get; set; }
	/// <summary>In Havana.</summary>
	float StatusIconMargin { get; set; }
	/// <summary>In Havana.</summary>
	float StatusIconScale { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform TrackedPlayerTransform { get; set; }
}
