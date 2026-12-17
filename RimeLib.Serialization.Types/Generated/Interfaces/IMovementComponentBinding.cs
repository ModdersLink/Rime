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

/// <summary>MovementComponentBinding, in Havana, Venice, Warsaw.</summary>
public interface IMovementComponentBinding : IEbxSerializable
{
	IAntRef AnimationControlled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef DisableAnimationControlExitVelocity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef DisableAnimationControlledCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef FeedbackCollisions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef ForceVelocityMode { get; set; }
}
