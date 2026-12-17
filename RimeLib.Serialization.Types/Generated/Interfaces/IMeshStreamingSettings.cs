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

/// <summary>MeshStreamingSettings, in Venice, Warsaw.</summary>
public interface IMeshStreamingSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool AsyncCreatesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DefragEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DefragTransferLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DefragTransfersEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float DistanceMin { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawInstanceBoxesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawLoadingListEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshListEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMissingListEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawNonStreamedListEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawPriorityListEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawStatsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DumpLoadedList { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxImmutableUsageEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DynamicLoadingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableGen4aPoolSizeOverrideSupport { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableGen4bPoolSizeOverrideSupport { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnablePcPoolSizeOverrideSupport { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ForceLod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HighestPriorityEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool InstantUnloadingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ListViewPageIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ListViewSortOrder { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxPendingLoadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxUnloadCountPerFrame { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OverridePoolSizes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint PoolHeadroomSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint PoolSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrioritizeNearestPointEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrioritizeTexturesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrioritizeVisibleLoadsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrioritizeVisibleLodsFirstEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrioritizeVisibleMeshesFirstEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PriorityJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrioritySpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3CellDefragTransferLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3CellPoolHeadroomSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3CellPoolSize { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ReservedDistancedInstanceCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ReservedPositionedInstanceCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UpdateEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UpdateJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseConditionalStreaming { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseSlowTexturePrio { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonFinalPoolSizeAdjustment { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonRetailPoolSizeAdjustment { get; set; }
}
