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

/// <summary>BFAISettingsData, in Venice.</summary>
public interface IBFAISettingsData : IAISettingsData
{
	/// <summary>In Venice.</summary>
	CtrRef<ICombatConstantData> CombatConstants { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IFollowConstantData> FollowConstants { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMovementConstantData> MovementConstants { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISearchAndDestroyConstantData> SearchAndDestroyConstants { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITurretControlConstantData> TurretControlConstants { get; set; }
}
