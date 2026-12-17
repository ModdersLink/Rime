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

/// <summary>ClimbLadderBinding, in Havana, Venice, Warsaw.</summary>
public interface IClimbLadderBinding : IEbxSerializable
{
	IAntRef ClimbLadderConnectPhase { get; set; }
	IAntRef ClimbLadderPhase { get; set; }
	IAntRef ClimbLadderTransitionPhase { get; set; }
	IAntRef FallHigh { get; set; }
	IAntRef LadderTopTransition { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef LadderVariation { get; set; }
	IAntRef OnLadder { get; set; }
}
