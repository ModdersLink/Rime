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

/// <summary>TextureStreamingSettings, in Venice, Warsaw.</summary>
public interface ITextureStreamingSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool AsyncCreatesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ChunkLoadEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DefragEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DefragFrameTransferLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DefragTransfersEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawLoadingListEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawPriorityListEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawStatsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTextureFormatStatsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTextureGroupStatsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DumpLoadedList { get; set; }
	/// <summary>In Venice.</summary>
	bool DxImmutableUsageEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DynamicLoadingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableGen4aPoolSizeOverrideSupport { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableGen4bPoolSizeOverrideSupport { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FadeMipmapTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FadeMipmapsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ForceMipmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceWantedEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ImmutableUsageEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool InstantUnloadingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ListViewPageIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LoadMipmapsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxFrameTextureCreateCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxFrameTextureCreateSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxMipmapCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxPendingLoadCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxPendingUnloadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxTextureSizeKb { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MinMipmapCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MinTextureSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MipmapBias { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MipmapsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint OnDemandPoolSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OnlyWantedInPool { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OverridePoolSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PoolEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint PoolHeadroomSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint PoolSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PriorityThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureUpdateEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UnloadInPlaceEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UpdateEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UploadMipmapsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseConditionalStreaming { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonFinalPoolSizeAdjustment { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonRetailPoolSizeAdjustment { get; set; }
}
