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

/// <summary>SkillMatchScoreboardColumnInfo, in Havana.</summary>
public interface ISkillMatchScoreboardColumnInfo : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float ExpandWeight { get; set; }
	/// <summary>In Havana.</summary>
	bool RightSpacing { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment TextAlignment { get; set; }
	/// <summary>In Havana.</summary>
	float TextOffset { get; set; }
	/// <summary>In Havana.</summary>
	float Width { get; set; }
}
