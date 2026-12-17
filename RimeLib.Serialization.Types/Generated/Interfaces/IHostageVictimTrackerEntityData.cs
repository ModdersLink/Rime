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

/// <summary>HostageVictimTrackerEntityData, in Havana.</summary>
public interface IHostageVictimTrackerEntityData : ICarriableTrackerEntityData
{
	/// <summary>In Havana.</summary>
	bool AllowUnspottedIconTintEnemy { get; set; }
	/// <summary>In Havana.</summary>
	TeamId CarryingTeam { get; set; }
	/// <summary>In Havana.</summary>
	float DenialTime { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceIconTint { get; set; }
	/// <summary>In Havana.</summary>
	UIIconState ForcedIconTintState { get; set; }
	/// <summary>In Havana.</summary>
	int PlayersUntyingCount { get; set; }
	/// <summary>In Havana.</summary>
	UIIconMode StatusIconMode { get; set; }
	/// <summary>In Havana.</summary>
	string UnspottedIconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 UnspottedIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	TeamId UnspottedIconOwnerTeam { get; set; }
	/// <summary>In Havana.</summary>
	string UnspottedStatusIconName { get; set; }
	/// <summary>In Havana.</summary>
	float UntyingIconPulseTime { get; set; }
	/// <summary>In Havana.</summary>
	float UntyingTime { get; set; }
}
