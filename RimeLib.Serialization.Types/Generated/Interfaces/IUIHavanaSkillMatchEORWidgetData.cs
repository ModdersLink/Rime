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

/// <summary>UIHavanaSkillMatchEORWidgetData, in Havana.</summary>
public interface IUIHavanaSkillMatchEORWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	bool ClipOffScreenDivisions { get; set; }
	/// <summary>In Havana.</summary>
	int IconPositionYOffset { get; set; }
	/// <summary>In Havana.</summary>
	int IconSize { get; set; }
	/// <summary>In Havana.</summary>
	float NewRankScale { get; set; }
	/// <summary>In Havana.</summary>
	float NonNewRankAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float NonOldRankAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float OldRankScale { get; set; }
	/// <summary>In Havana.</summary>
	int ParentScreenWidth { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> RankFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	int RankLabelWidth { get; set; }
	/// <summary>In Havana.</summary>
	int RankSpacing { get; set; }
	/// <summary>In Havana.</summary>
	int TextPositionY { get; set; }
	/// <summary>In Havana.</summary>
	float TextScale { get; set; }
}
