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

/// <summary>NetworkSettings, in Venice, Warsaw.</summary>
public interface INetworkSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	string ClientConnectionDebugFilePrefix { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ClientPort { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ClientToServerGhostReserveAfterDeleteCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ConnectTimeout { get; set; }
	/// <summary>In Warsaw.</summary>
	float DefaultHighFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	uint GhostReserveAfterDeleteCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool IncrementServerPortOnFail { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxClientCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxClientFrameSize { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxClientToServerGhostCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxGhostCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxServerFrameSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float PacketLossLogInterval { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ProtocolVersion { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ServerAddress { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ServerConnectionDebugFilePrefix { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ServerPort { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeNudgeBias { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeNudgeGhostFrequencyFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TimeSyncEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string TitleId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseFrameManager { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string XlspAddress { get; set; }
}
