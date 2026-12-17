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

/// <summary>ServerMetricsSettings, in Venice, Warsaw.</summary>
public interface IServerMetricsSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool CompressTransactions { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DbxReportEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DevelopmentTelemetryEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool JuiceTelemetryEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	string LogSettingsPrefix { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PerformanceProfileStateEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PerformanceTelemetryEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ReportName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TickTelemetryEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TransactionTelemetryEnabled { get; set; }
}
