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

/// <summary>VeniceGameplayLevelDescriptionComponent, in Havana, Venice, Warsaw.</summary>
public interface IVeniceGameplayLevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 AdaptiveCamoColor1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 AdaptiveCamoColor2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 AdaptiveCamoColor3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 AdaptiveCamoColor4 { get; set; }
	bool AllowParachuteFromMobileSpawnpoint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DefaultTeam1Faction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DefaultTeam2Faction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DefaultTeam3Faction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DefaultTeam4Faction { get; set; }
}
