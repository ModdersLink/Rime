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

/// <summary>RspPresetPlatformSettingConstraints, in Havana.</summary>
public interface IRspPresetPlatformSettingConstraints : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<int> Platforms { get; set; }
	/// <summary>In Havana.</summary>
	List<IRspPresetSettingConstraints> PresetSettingsConstraints { get; set; }
}
