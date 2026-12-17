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

/// <summary>InterpolationManagerSettings, in Warsaw.</summary>
public interface IInterpolationManagerSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	float PIDMissingPacketCorrTimer { get; set; }
	/// <summary>In Warsaw.</summary>
	float PIDMissingPacketTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDConstKNeg { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDConstKNegHF { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDConstKPos { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDConstTDNeg { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDConstTDPos { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDConstTINeg { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDConstTIPos { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDIncreaseDueToMissingPacket { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDLatencyTol { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDMaxChangePerSec { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDMaxChangePerSecHFScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeNudgePIDPacketDeltaTimeTol { get; set; }
}
