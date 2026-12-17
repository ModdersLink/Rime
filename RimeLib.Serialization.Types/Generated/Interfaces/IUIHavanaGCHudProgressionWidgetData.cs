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

/// <summary>UIHavanaGCHudProgressionWidgetData, in Havana.</summary>
public interface IUIHavanaGCHudProgressionWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float AnimOffset { get; set; }
	/// <summary>In Havana.</summary>
	float AnimationDuration { get; set; }
	/// <summary>In Havana.</summary>
	ScoringBucket ByTheBookBucket { get; set; }
	/// <summary>In Havana.</summary>
	float DisplayDuration { get; set; }
	/// <summary>In Havana.</summary>
	float FadeInDuration { get; set; }
	/// <summary>In Havana.</summary>
	float FadeOutDuration { get; set; }
	/// <summary>In Havana.</summary>
	bool IsHud { get; set; }
	/// <summary>In Havana.</summary>
	bool IsInFrontEnd { get; set; }
	/// <summary>In Havana.</summary>
	bool IsLeftRightAnimation { get; set; }
	/// <summary>In Havana.</summary>
	float SolidFillDelay { get; set; }
}
