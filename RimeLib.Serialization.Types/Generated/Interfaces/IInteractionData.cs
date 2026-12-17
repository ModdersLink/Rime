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

/// <summary>InteractionData, in Havana, Warsaw.</summary>
public interface IInteractionData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceToInteract { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int InteractInputAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxLookAtAngle { get; set; }
}
