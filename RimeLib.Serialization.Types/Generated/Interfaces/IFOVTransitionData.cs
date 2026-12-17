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

/// <summary>FOVTransitionData, in Havana, Warsaw.</summary>
public interface IFOVTransitionData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float EndEarly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Invert { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Shape { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartJump { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	FOVTransitionType TransitionType { get; set; }
}
