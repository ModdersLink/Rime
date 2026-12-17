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

/// <summary>UISettings, in Havana, Venice, Warsaw.</summary>
public interface IUISettings : ISystemSettings
{
	CtrRef<IUIBundlesAsset> Bundles { get; set; }
	/// <summary>In Venice.</summary>
	IDataCopSettings DataCop { get; set; }
	bool DrawEnable { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableJobs { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIImmediateModeFontConfigurationAsset> FontConfiguration { get; set; }
	/// <summary>In Warsaw.</summary>
	bool JobsEnabled { get; set; }
	LanguageFormat Language { get; set; }
	bool OneBundlePerGraph { get; set; }
	CtrRef<IProfileOptionsAsset> ProfileOptions { get; set; }
	/// <summary>In Havana.</summary>
	bool ReduceUpdateInDeployScreen { get; set; }
	/// <summary>In Havana.</summary>
	bool ScaleformSafeMode { get; set; }
	UISystemType System { get; set; }
}
