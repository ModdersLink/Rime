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

/// <summary>UITooltipAsset, in Havana.</summary>
public interface IUITooltipAsset : IAsset
{
	/// <summary>In Havana.</summary>
	string ActionName { get; set; }
	/// <summary>In Havana.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Havana.</summary>
	int FixedWidth { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceTooltip { get; set; }
	/// <summary>In Havana.</summary>
	float GlobalOffsetX { get; set; }
	/// <summary>In Havana.</summary>
	float GlobalOffsetY { get; set; }
	/// <summary>In Havana.</summary>
	float IconScalePixels { get; set; }
	/// <summary>In Havana.</summary>
	int ImageHeight { get; set; }
	/// <summary>In Havana.</summary>
	string ImageName { get; set; }
	/// <summary>In Havana.</summary>
	int ImageWidth { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 LinePadding { get; set; }
	/// <summary>In Havana.</summary>
	List<IUITooltipLine> Lines { get; set; }
	/// <summary>In Havana.</summary>
	int NumberReminders { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowIcon { get; set; }
	/// <summary>In Havana.</summary>
	bool TriggerWithoutPriorTutorial { get; set; }
}
