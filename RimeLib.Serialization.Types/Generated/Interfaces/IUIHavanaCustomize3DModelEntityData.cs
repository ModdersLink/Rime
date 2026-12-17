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

/// <summary>UIHavanaCustomize3DModelEntityData, in Havana.</summary>
public interface IUIHavanaCustomize3DModelEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float GamepadZoomSpeed { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 GunBenchReticuleViewportOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 GunBenchSoldierOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 GunBenchSoldierRotation { get; set; }
	/// <summary>In Havana.</summary>
	float MouseRotationSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float MouseZoomSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float NetworkThrottleTimer { get; set; }
	/// <summary>In Havana.</summary>
	int NextSlot { get; set; }
	/// <summary>In Havana.</summary>
	int NextState { get; set; }
	/// <summary>In Havana.</summary>
	int NextTab { get; set; }
	/// <summary>In Havana.</summary>
	int NextTemplate { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	string RotateBtnPromptSid { get; set; }
	/// <summary>In Havana.</summary>
	float RotationLerpSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float RotationSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float ScreenWidthPercent { get; set; }
	/// <summary>In Havana.</summary>
	List<ICustomizeItemData> SlotItemOffsetInfo { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 SoldierOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 SoldierRotation { get; set; }
	/// <summary>In Havana.</summary>
	float SoldierRotationSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float SpawnAntiSpamCountdown { get; set; }
	/// <summary>In Havana.</summary>
	string SwitchToRotateModeSid { get; set; }
	/// <summary>In Havana.</summary>
	string SwitchToZoomModeSid { get; set; }
	/// <summary>In Havana.</summary>
	List<Vec3> Team1VehicleOffsets { get; set; }
	/// <summary>In Havana.</summary>
	List<Vec3> Team2VehicleOffsets { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 VehicleOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 VehicleRotation { get; set; }
	/// <summary>In Havana.</summary>
	float VehicleRotationSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponAccessoryPivotLerpSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponZoomFarLimitMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	string ZoomBtnPromptSid { get; set; }
}
