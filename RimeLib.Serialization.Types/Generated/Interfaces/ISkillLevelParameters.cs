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

/// <summary>SkillLevelParameters, in Havana, Warsaw.</summary>
public interface ISkillLevelParameters : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	ISkillLevelComponent KDR { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISkillLevelComponent KPM { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumTimeRequired { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OldValueWeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISkillLevelComponent SPM { get; set; }
}
