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

/// <summary>MatchmakingSlotUtilizationRule, in Havana, Warsaw.</summary>
public interface IMatchmakingSlotUtilizationRule : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxPercentage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MinPercentage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint PreferredPercentage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string RangeOffsetListName { get; set; }
}
