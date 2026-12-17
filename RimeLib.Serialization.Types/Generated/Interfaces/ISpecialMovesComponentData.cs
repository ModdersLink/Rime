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

/// <summary>SpecialMovesComponentData, in Venice, Warsaw.</summary>
public interface ISpecialMovesComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	ISpecialMovesBinding Binding { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISpecialMoveStateData DeathState { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISpecialMoveStateData> IndexedDeathStates { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISpecialMoveStateData> IndexedSpecialAnimationStates { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISpecialMoveVaultStateCriteria> IndexedVaultOverHighStates { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISpecialMoveVaultStateCriteria> IndexedVaultOverLowStates { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ISpecialMoveVaultStateCriteria> IndexedVaultUpStates { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISpecialMoveStateData SpecialAnimationState { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISpecialMoveStateData SprintToProneState { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISpecialMoveStateData VaultOverHighState { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISpecialMoveStateData VaultOverLowState { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISpecialMoveStateData VaultUpHighState { get; set; }
}
