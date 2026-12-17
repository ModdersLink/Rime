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

/// <summary>PresetTypeConfig, in Havana, Venice, Warsaw.</summary>
public interface IPresetTypeConfig : IEbxSerializable
{
	string DescSid { get; set; }
	string Key { get; set; }
	List<ILockedSettingConfig> LockedSettings { get; set; }
	string NameSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IRSPPlatformSetting> PlatformSettings { get; set; }
	/// <summary>In Havana.</summary>
	List<int> Platforms { get; set; }
	/// <summary>In Venice.</summary>
	bool Predefined { get; set; }
	int PresetId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerType { get; set; }
}
