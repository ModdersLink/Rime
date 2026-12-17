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

/// <summary>UIHavanaFullScreenTutorialWidgetData, in Havana.</summary>
public interface IUIHavanaFullScreenTutorialWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float ContinueEnableDelay { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FontStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SpecificContinueButtonFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	float ToolTipIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	float ToolTipIconTextOffset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TooltipFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	float TooltipHeight { get; set; }
}
