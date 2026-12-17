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

/// <summary>UIMatchmakingDescription, in Havana, Warsaw.</summary>
public interface IUIMatchmakingDescription : IUIItemDescription
{
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Experiences { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HasTutorialVideo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Header { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Identifier { get; set; }
	/// <summary>In Warsaw.</summary>
	IList<GamePlatform> IncludedPlatforms { get; set; }
	/// <summary>In Havana.</summary>
	int QuickMatchDisableMask { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowSubScreen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SortIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IUIMatchmakingGamemodeMappack> SupportedMapPacks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string VideoThumbnailPath { get; set; }
	/// <summary>In Warsaw.</summary>
	bool isPremiumPlaylist { get; set; }
}
