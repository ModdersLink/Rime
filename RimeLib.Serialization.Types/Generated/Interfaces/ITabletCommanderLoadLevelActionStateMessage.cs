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

/// <summary>TabletCommanderLoadLevelActionStateMessage, in Warsaw.</summary>
public interface ITabletCommanderLoadLevelActionStateMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderActionState> ActionStates { get; set; }
	/// <summary>In Warsaw.</summary>
	uint EarlyWarningDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	RadarScanMode InfantryScanDir { get; set; }
	/// <summary>In Warsaw.</summary>
	RadarScanMode VehicleScanDir { get; set; }
}
