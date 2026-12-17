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

/// <summary>AntiSpamConfig, in Havana, Venice, Warsaw.</summary>
public interface IAntiSpamConfig : IEbxSerializable
{
	float DetectionInterval { get; set; }
	uint DetectionIntervalMaxMessageCount { get; set; }
	string NotificationSid { get; set; }
	uint SecondsBlocked { get; set; }
	uint ServerSideMessageCountTolerance { get; set; }
	uint ServerSideSecondsBlockedTolerance { get; set; }
	string StillBlockedSid { get; set; }
	CtrRef<ISoundWaveAsset> WarningSound { get; set; }
}
