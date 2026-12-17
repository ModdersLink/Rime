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

/// <summary>RSPSettings, in Havana, Warsaw.</summary>
public interface IRSPSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IMapRotationConfig> MapRotations { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ISettingConfig> PresetSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IPresetTypeConfig> PresetTypes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ISettingsRangeConfig> SettingsRanges { get; set; }
}
