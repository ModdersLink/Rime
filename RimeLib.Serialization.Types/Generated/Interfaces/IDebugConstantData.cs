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

/// <summary>DebugConstantData, in Venice.</summary>
public interface IDebugConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	float BotDebugDistance { get; set; }
	/// <summary>In Venice.</summary>
	uint GraphDataBuffer { get; set; }
	/// <summary>In Venice.</summary>
	float InViewModeFOV { get; set; }
	/// <summary>In Venice.</summary>
	bool InaccuracyEnabled { get; set; }
	/// <summary>In Venice.</summary>
	float MinDecisionTime { get; set; }
}
