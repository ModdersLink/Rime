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

/// <summary>DecalSettings, in Havana, Venice, Warsaw.</summary>
public interface IDecalSettings : ISystemSettings
{
	bool DebugMemUsageEnable { get; set; }
	bool DebugWarningsEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint DecalImpactLifetimeMs { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint DecalImpactPoolSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawDecalReflectionOnBreakableModelEnable { get; set; }
	bool DrawEnable { get; set; }
	bool Enable { get; set; }
	/// <summary>In Havana.</summary>
	uint MaxTriProcessLimitPerUpdate { get; set; }
	bool NvidiaStreamOutputWorkaroundEnable { get; set; }
	/// <summary>In Havana.</summary>
	uint OffscreenDecalAtlasRenderTargetHeight { get; set; }
	/// <summary>In Havana.</summary>
	uint OffscreenDecalAtlasRenderTargetWidth { get; set; }
	/// <summary>In Havana.</summary>
	bool OffscreenDecalRenderDrawDebug { get; set; }
	/// <summary>In Havana.</summary>
	bool OffscreenDecalRenderTargetClear { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 OffscreenDecalRenderTargetClearColor { get; set; }
	/// <summary>In Havana.</summary>
	uint OffscreenDecalRenderTargetHeight { get; set; }
	/// <summary>In Havana.</summary>
	uint OffscreenDecalRenderTargetWidth { get; set; }
	/// <summary>In Havana.</summary>
	OffscreenDecalResourceAlloc OffscreenDecalResourceAllocType { get; set; }
	/// <summary>In Havana.</summary>
	bool OffscreenDecalSystemEnable { get; set; }
	/// <summary>In Havana.</summary>
	uint OffscreenDecalTextureEntryCount { get; set; }
	uint RingBufferMaxVertexCount { get; set; }
	/// <summary>In Havana.</summary>
	uint SkipExpensiveMeshThreshold { get; set; }
	uint StaticBufferMaxVertexCount { get; set; }
	bool SystemEnable { get; set; }
	bool SystemEnable2 { get; set; }
}
