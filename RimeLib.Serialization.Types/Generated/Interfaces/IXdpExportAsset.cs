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

/// <summary>XdpExportAsset, in Warsaw.</summary>
public interface IXdpExportAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	List<string> ExportedAchievements { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IXdpStatCodeData> ExportedStats { get; set; }
	/// <summary>In Warsaw.</summary>
	float PerLevelProgression { get; set; }
}
