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

/// <summary>SlowMotionEntityData, in Venice, Warsaw.</summary>
public interface ISlowMotionEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ScaleDownTransitionTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ScaleUpTransitionTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeScale { get; set; }
}
