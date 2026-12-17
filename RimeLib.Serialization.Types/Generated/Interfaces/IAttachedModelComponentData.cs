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

/// <summary>AttachedModelComponentData, in Havana.</summary>
public interface IAttachedModelComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	Vec3 AttachInactiveOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 AttachInactiveRotations { get; set; }
	/// <summary>In Havana.</summary>
	bool HideFlagWhenModelIsInactive { get; set; }
	/// <summary>In Havana.</summary>
	bool MakeModelInvisibleWhenInactive { get; set; }
	/// <summary>In Havana.</summary>
	string ParentActiveAttachBoneName { get; set; }
	/// <summary>In Havana.</summary>
	string ParentInactiveAttachBoneName { get; set; }
	/// <summary>In Havana.</summary>
	float PrevUndeployTimer { get; set; }
	/// <summary>In Havana.</summary>
	float PrevUndeployTimer1P { get; set; }
	/// <summary>In Havana.</summary>
	bool PreventPronePose { get; set; }
	/// <summary>In Havana.</summary>
	float RevivedActiveDelayTimer { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerCrouchActiveOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerCrouchActiveRotations { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerCrouchInactiveOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerCrouchInactiveRotations { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerProneActiveOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerProneActiveRotations { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerProneInactiveOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerProneInactiveRotations { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerStandActiveOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerStandActiveRotations { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerStandInactiveOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ServerStandInactiveRotations { get; set; }
}
