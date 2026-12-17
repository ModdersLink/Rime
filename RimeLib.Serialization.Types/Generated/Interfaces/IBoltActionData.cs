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

/// <summary>BoltActionData, in Havana, Venice, Warsaw.</summary>
public interface IBoltActionData : IEbxSerializable
{
	float BoltActionDelay { get; set; }
	float BoltActionTime { get; set; }
	bool ForceBoltActionOnFireTrigger { get; set; }
	bool HoldBoltActionUntilFireRelease { get; set; }
	bool HoldBoltActionUntilZoomRelease { get; set; }
	bool ReturnToZoomAfterBoltAction { get; set; }
	bool UnZoomOnBoltAction { get; set; }
}
