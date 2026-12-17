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

/// <summary>VeniceUISettings, in Havana, Venice, Warsaw.</summary>
public interface IVeniceUISettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	bool AllowNetworkGraphGen4b { get; set; }
	bool GetStatsInOnlineFlow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string GradientTexturePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IMSettingsAssetPath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsDemoMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LoadingTransitionTexturePath { get; set; }
	string MetaDataAssetPath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string PlatformOverride { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SavingTransitionTexturePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerBannerTexturePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowConnectionHUDIcons { get; set; }
	/// <summary>In Warsaw.</summary>
	string TwinkleScreenPath { get; set; }
	/// <summary>In Warsaw.</summary>
	string TwinkleWidgetPath { get; set; }
}
