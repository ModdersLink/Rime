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

/// <summary>PlayerScore, in Venice, Warsaw.</summary>
public interface IPlayerScore : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	uint Deaths { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int GlobalScoreOriginal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int GlobalScoreUpdated { get; set; }
	/// <summary>In Venice.</summary>
	uint GunMasterLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Kills { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Rank { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Score { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ScoreMultiplier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Time { get; set; }
}
