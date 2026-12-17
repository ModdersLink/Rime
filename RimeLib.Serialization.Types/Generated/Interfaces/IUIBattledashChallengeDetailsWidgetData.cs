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

/// <summary>UIBattledashChallengeDetailsWidgetData, in Warsaw.</summary>
public interface IUIBattledashChallengeDetailsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	List<IUIBattledashDetailPane> ChallengeDetailsItems { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFontStyle> InfoFont { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ListPaneWidget { get; set; }
}
