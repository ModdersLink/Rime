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

/// <summary>WindowSettings, in Havana, Venice, Warsaw.</summary>
public interface IWindowSettings : ISystemSettings
{
	bool AutoSize { get; set; }
	/// <summary>In Venice.</summary>
	bool BordersEnable { get; set; }
	bool EnableEscape { get; set; }
	bool EnableInputOnActivate { get; set; }
	bool FullscreenAutoSize { get; set; }
	/// <summary>In Venice.</summary>
	bool FullscreenWhenJoiningServer { get; set; }
	uint Height { get; set; }
	bool HibernateOnClose { get; set; }
	bool Hidden { get; set; }
	bool Minimized { get; set; }
	int PosX { get; set; }
	int PosY { get; set; }
	uint Width { get; set; }
}
