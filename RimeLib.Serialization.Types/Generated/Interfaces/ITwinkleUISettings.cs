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

/// <summary>TwinkleUISettings, in Warsaw.</summary>
public interface ITwinkleUISettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	float DebugMemoryBudgetFrontEnd { get; set; }
	/// <summary>In Warsaw.</summary>
	float DebugMemoryBudgetInGame { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DisableFontLoading { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DisableTextureLoading { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DynamicAtlasSize { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableInputConceptsForJS { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableTwinkleSpecificInputConceptsForJS { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HttpCacheEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HttpCacheWritesEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	string JsBundle { get; set; }
	/// <summary>In Warsaw.</summary>
	string JsBundleProtocol { get; set; }
	/// <summary>In Warsaw.</summary>
	string JsHost { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxSingleTexturesNum { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxTexturePackingHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxTexturePackingWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OperationsGlobeLogicEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	string RemoteBindHost { get; set; }
	/// <summary>In Warsaw.</summary>
	int RemoteBindPort { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ResizeRootSurfaceToScreen { get; set; }
	/// <summary>In Warsaw.</summary>
	string ScriptEngineBackend { get; set; }
	/// <summary>In Warsaw.</summary>
	uint StaticAtlasSize { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ITwinkleStaticBundlesAsset> StaticBundle { get; set; }
	/// <summary>In Warsaw.</summary>
	float SuspendLingeringTimeout { get; set; }
	/// <summary>In Warsaw.</summary>
	string TwinkleScreenPath { get; set; }
	/// <summary>In Warsaw.</summary>
	string TwinkleWidgetPath { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseManifestBundle { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseTwinkleOverlay { get; set; }
}
