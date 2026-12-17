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

/// <summary>AreaBookingSettings, in Havana, Warsaw.</summary>
public interface IAreaBookingSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float CorpseBookingTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EnemyTeamBookingRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FriendlyTeamBookingRadius { get; set; }
}
