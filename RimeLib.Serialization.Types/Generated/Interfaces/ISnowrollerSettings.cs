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

/// <summary>SnowrollerSettings, in Warsaw.</summary>
public interface ISnowrollerSettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	bool ShutdownGameOnError { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShutdownOnLevelLoad { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkipOnlineFlow { get; set; }
}
