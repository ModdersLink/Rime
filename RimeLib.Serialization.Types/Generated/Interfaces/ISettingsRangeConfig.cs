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

/// <summary>SettingsRangeConfig, in Havana, Warsaw.</summary>
public interface ISettingsRangeConfig : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string Key { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IRSPPlatformSettingRange> PlatformRanges { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ISettingRange> Ranges { get; set; }
}
