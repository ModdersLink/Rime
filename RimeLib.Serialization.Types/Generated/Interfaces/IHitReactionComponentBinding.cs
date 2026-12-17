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

/// <summary>HitReactionComponentBinding, in Havana, Venice, Warsaw.</summary>
public interface IHitReactionComponentBinding : IEbxSerializable
{
	IAntRef AllowKillFromAnimation { get; set; }
	IAntRef BoneType { get; set; }
	IAntRef Direction { get; set; }
	IAntRef FiringDistance { get; set; }
	IAntRef Hit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef HitByAIPlayer { get; set; }
	IAntRef Immortal { get; set; }
	IAntRef ImpactType { get; set; }
	IAntRef RandomAnimationIndex { get; set; }
}
