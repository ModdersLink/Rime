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

/// <summary>TabletCommanderMutinyState, in Warsaw.</summary>
public interface ITabletCommanderMutinyState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte ActiveSquadCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MutinyDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	float MutinyTreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	byte NegativeRatingCount { get; set; }
}
