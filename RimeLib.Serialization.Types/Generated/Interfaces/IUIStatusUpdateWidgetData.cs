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

/// <summary>UIStatusUpdateWidgetData, in Havana.</summary>
public interface IUIStatusUpdateWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	string BackFillerTexture { get; set; }
	/// <summary>In Havana.</summary>
	string BackLeftTexture { get; set; }
	/// <summary>In Havana.</summary>
	string BackRightTexture { get; set; }
	/// <summary>In Havana.</summary>
	float FadeSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float LineSpacing { get; set; }
	/// <summary>In Havana.</summary>
	int MaxStatusCount { get; set; }
	/// <summary>In Havana.</summary>
	float QuickFadeSpeed { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatbarStyle { get; set; }
	/// <summary>In Havana.</summary>
	float TranslationSpeed { get; set; }
}
