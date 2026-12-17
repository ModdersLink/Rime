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

/// <summary>SoldierEmoteBinding, in Havana, Venice, Warsaw.</summary>
public interface ISoldierEmoteBinding : IEbxSerializable
{
	IAntRef EmoteAttackCapturePoint { get; set; }
	IAntRef EmoteDefendCapturePoint { get; set; }
	IAntRef EmoteFollowMe { get; set; }
	IAntRef EmoteGoGoGo { get; set; }
	IAntRef EmoteMoveToPosition { get; set; }
	IAntRef EmoteNeedARide { get; set; }
	IAntRef EmoteNeedAmmo { get; set; }
	IAntRef EmoteNeedBackup { get; set; }
	IAntRef EmoteNeedMedic { get; set; }
	IAntRef EmoteNo { get; set; }
	IAntRef EmoteOk { get; set; }
	IAntRef EmoteSorry { get; set; }
	IAntRef EmoteSpot { get; set; }
	IAntRef EmoteThanks { get; set; }
	IAntRef IsSquadLeader { get; set; }
	IAntRef Speak { get; set; }
}
