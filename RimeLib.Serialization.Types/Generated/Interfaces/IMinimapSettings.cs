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

/// <summary>MinimapSettings, in Warsaw.</summary>
public interface IMinimapSettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	float MipBias { get; set; }
	/// <summary>In Warsaw.</summary>
	float TileFadeInSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float TileFadeOutSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseSparseMipRange { get; set; }
}
