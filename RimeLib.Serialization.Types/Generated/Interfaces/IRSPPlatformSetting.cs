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

/// <summary>RSPPlatformSetting, in Havana, Warsaw.</summary>
public interface IRSPPlatformSetting : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<ILockedSettingConfig> LockedSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<GamePlatform> Platforms { get; set; }
}
