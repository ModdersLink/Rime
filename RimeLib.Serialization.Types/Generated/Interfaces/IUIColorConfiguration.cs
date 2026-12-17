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

/// <summary>UIColorConfiguration, in Havana, Warsaw.</summary>
public interface IUIColorConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Commander { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Enemy { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor EnemyInvestigate { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor EnemySearch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Neutral { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ObjectOfInterest1 { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ObjectOfInterest2 { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor SPScoringAmountColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Spectator { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Squad { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor StatBase { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor StatDecrease { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor StatIncrease { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor TaggedFriendlyNpc { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Team { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Team1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Team2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Team3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Team4 { get; set; }
}
