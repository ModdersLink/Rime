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

/// <summary>UIScoreboardCompData, in Havana, Venice, Warsaw.</summary>
public interface IUIScoreboardCompData : IUIComponentData
{
	/// <summary>In Havana.</summary>
	List<string> LegendaryLevelSmallIconName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxUpdateInterval { get; set; }
	/// <summary>In Havana.</summary>
	List<IRankTextureInfo> RankInfos { get; set; }
	/// <summary>In Havana.</summary>
	List<string> SkillMatchSmallIconName { get; set; }
}
