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

/// <summary>AnimatedTransformEntityData, in Venice, Warsaw.</summary>
public interface IAnimatedTransformEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef Animatable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string BoneName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef Controller { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ExternalTime { get; set; }
}
