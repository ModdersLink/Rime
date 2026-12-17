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

/// <summary>NetworkPerfOverlaySettings, in Warsaw.</summary>
public interface INetworkPerfOverlaySettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool DrawBehindServerTime { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDownStreamGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawFreqGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawNetworkDelayGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawNetworkVariationGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawPacketLossGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawProjectileGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawReceiveRateGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawServerFps { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec2 GraphPos { get; set; }
	/// <summary>In Warsaw.</summary>
	uint LegendDisplayFormat { get; set; }
}
