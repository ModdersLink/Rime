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

/// <summary>AILocoComponentData, in Havana, Venice, Warsaw.</summary>
public interface IAILocoComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AimWithFifaLoco { get; set; }
	int AnimationEntitySpacePriority { get; set; }
	IAILocoBinding Binding { get; set; }
	IAILocoCoverBinding CoverBinding { get; set; }
	/// <summary>In Havana.</summary>
	IAILocoDodgeSettings DodgeSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 FacingTargetPosition { get; set; }
	/// <summary>In Havana.</summary>
	IAILocoStrafeSettings StrafeSettings { get; set; }
	IAILocoVaultBinding VaultBinding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WantedPitch { get; set; }
	float WantedYaw { get; set; }
}
