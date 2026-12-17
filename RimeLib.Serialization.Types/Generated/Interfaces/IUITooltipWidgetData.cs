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

/// <summary>UITooltipWidgetData, in Havana, Warsaw.</summary>
public interface IUITooltipWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	int CharacterWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FadeInDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FadeOutDuration { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceTooltip { get; set; }
	/// <summary>In Havana.</summary>
	int IconToLeftBorderPadding { get; set; }
	/// <summary>In Havana.</summary>
	int IconToTextPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineSpacing { get; set; }
	/// <summary>In Havana.</summary>
	float Padding { get; set; }
	/// <summary>In Havana.</summary>
	int PaddingTextToLeft { get; set; }
	/// <summary>In Havana.</summary>
	int PaddingTextToRight { get; set; }
	/// <summary>In Havana.</summary>
	int PaddingToBottom { get; set; }
	/// <summary>In Havana.</summary>
	int PaddingToTop { get; set; }
	/// <summary>In Havana.</summary>
	int SpaceBetweenWrappedLines { get; set; }
}
