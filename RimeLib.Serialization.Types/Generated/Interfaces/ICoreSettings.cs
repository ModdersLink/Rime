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

/// <summary>CoreSettings, in Venice, Warsaw.</summary>
public interface ICoreSettings : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	string AvailableLanguages { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CrashOnFatalErrors { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DebugOutputMode { get; set; }
	/// <summary>In Warsaw.</summary>
	CoreLogLevel DialogLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DisplayAsserts { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableLocalization { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableSpikePacketBuffering { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string GameConfigurationName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HardwareCpuBias { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HardwareGpuBias { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	HardwareProfile HardwareProfile { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Host { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string HostUser { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string HostUserDomain { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string InitSeed { get; set; }
	/// <summary>In Venice.</summary>
	int JobProcessorCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LiveEditingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CoreLogLevel LogLevel { get; set; }
	/// <summary>In Venice.</summary>
	int MaxJobThreadCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ProfileDirectoryName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RandomSessionId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RandomTickSeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RandomTimeSeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScatterJobYieldGranularity { get; set; }
	/// <summary>In Venice.</summary>
	bool UseDiskCaching { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseStorageServer { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UserLogEnabled { get; set; }
}
