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

/// <summary>MeshMergingSettings, in Venice.</summary>
public interface IMeshMergingSettings : IDataContainer
{
	/// <summary>In Venice.</summary>
	bool ClearMergeReport { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawDebugTexturesEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawStatsEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice.</summary>
	int StatsLodIndex { get; set; }
	/// <summary>In Venice.</summary>
	int StatsSeedIndex { get; set; }
	/// <summary>In Venice.</summary>
	bool TextureAtlasMergeEnable { get; set; }
	/// <summary>In Venice.</summary>
	uint TextureAtlasWidth { get; set; }
	/// <summary>In Venice.</summary>
	bool VirtualTextureArrayStreamingEnable { get; set; }
}
